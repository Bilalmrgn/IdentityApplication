using System.ComponentModel.DataAnnotations;

namespace IdentityApplication.Web.ViewModels
{
    public class SignupViewModel
    {
        [Required(ErrorMessage ="Kullanıcı adı boş bırakılamaz")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "email adı boş bırakılamaz")]
        [EmailAddress(ErrorMessage ="email formatı yanlış")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Telefon adı boş bırakılamaz")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Şifre adı boş bırakılamaz")]
        public string Password { get; set; }

    }
}
