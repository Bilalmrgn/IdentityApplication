using System.ComponentModel.DataAnnotations;

namespace IdentityApplication.Web.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Kullanıcı adı boş bırakılamaz.")]
        [Display(Name ="Kullanıcı Adı: ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre boş bırakılamaz.")]
        [Display(Name = "Şifre: ")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
