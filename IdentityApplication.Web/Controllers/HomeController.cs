using IdentityApplication.Web.EmailService;
using IdentityApplication.Web.Models;
using IdentityApplication.Web.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IdentityApplication.Web.Controllers
{

    public class HomeController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IEmailService _emailService;
        public HomeController(UserManager<User> userManager, SignInManager<User> signInManager, IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }
        public IActionResult Index()
        {
            return View();
        }

        //Login sayfası(get)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        //Login sayfası
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel, string? returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Action("Index", "Home");

            //ilk önce user bulunur
            var user = await _userManager.FindByEmailAsync(loginViewModel.Email);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Email veya şifre yanlış");
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(user, loginViewModel.Password, loginViewModel.RememberMe, true);

            if (result.Succeeded)
            {
                return Redirect(returnUrl);
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(new List<string> { "5 dakika boyunca sistem kilitlendi" });
            }

            foreach (var error in result.Error)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View();
        }

        //kayıt ol sayfası
        public IActionResult Signup()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Signup(SignupViewModel request)
        {
            var user = new User
            {
                UserName = request.UserName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
            };

            if (!ModelState.IsValid)
            {
                return View();
            }

            var result = await _userManager.CreateAsync(user, request.Password);

            if (result.Succeeded)
            {
                ViewBag.Message = "Üyelik kayıt işlemi başarıyla gerçekleşti.";

                return View();
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View();
        }

        //şifre sıfırlama işlemleri (reset password)
        public IActionResult ResetPassword()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            //ilk önce kullanıcının emailinin alınması gerekiyor
            var user = model.Email;

            //kullanıcı veritabanında var mı yok mu kontrol et
            var hasUser = await _userManager.FindByEmailAsync(user);

            if (hasUser == null)
            {
                ModelState.AddModelError(string.Empty, "bu email e kayıtlı kullanıcı yoktur");
                return View();
            }

            //eğer kullanıcı varsa burada email ve link işlemlerini yapacağız

            //password token oluşturulur
            string passwordResetToken = await _userManager.GeneratePasswordResetTokenAsync(hasUser);

            //token ürettikten sonra, şimdi ise link üretmemiz lazım
            string passwordResetLink = Url.Action("ResetPasswod", "Home", new { userId = hasUser.Id, Token = passwordResetToken });

            /*
             * program.cs sınıfında bu şeilde bir token süresi belirledik.
builder.Services.Configure<DataProtectionTokenProviderOptions>(opt =>
{
    opt.TokenLifespan = TimeSpan.FromHours(5); //5 saatlik token süresi ekledik
});
             */

            //şimdi benim email gönderme işlemini yapmam lazım. Bunu ise email service ile yaptık
            await _emailService.SendResetPasswordEmail(passwordResetLink, hasUser.Email);//burada benden sendreset metodum toemail ve resetlink adında 2 tane alan ekliyor. ToEmail: kime gidicek = hasuser.email
            //passwordResetLink göndermemin nedeni: şifreyi sıfırlayacağım link

            TempData["success"] = "Şifre sıfırlama email i adresinize gönderildi";

            return RedirectToAction(nameof(ResetPassword));
        }


        //şifre sıfırlama sayfanın oluşturulması
        public IActionResult ResetPasswordPage(string userId, string token)
        {
            //bu sayfanın amacı şifre sıfırlama sayfanın oluşturulması
            TempData["userId"] = userId;//Şifreyi kimin sıfırlayacağını (userId)
            TempData["token"] = token;//bu işlemi yapmaya yetkisi olup olmadığını (token) bilmek için

            return View();
        }
        //şifre sıfırlama sayfanın oluşturulması
        public async IActionResult ResetPasswordPage(ResetPasswordPageViewModel model)
        {
            var userId = TempData["userId"].ToString();
            var token = TempData["token"].ToString();

            //kullanıcı bulunur
            var hasUser = await _userManager.FindByIdAsync(userId);
            if (hasUser == null)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı bulunamadı");
                return View();
            }

            //yeni şifre oluşturma
            var result = await _userManager.ResetPasswordAsync(hasUser, token, model.Password);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "şifre başarıyla yenilendi";
            }
            else
            {
                ModelState.AddModelError(result.Errors.Select(x => x.Description).ToList());
            }

            return View();
        }
    }
}
