using IdentityApplication.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityApplication.Web.Controllers
{
    public class MemberController : Controller
    {
        private readonly SignInManager<User> _signInManager;
        public MemberController(SignInManager<User> signInManager)
        {
            _signInManager = signInManager;
        }
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Home","Index");
        }

    }
} 
