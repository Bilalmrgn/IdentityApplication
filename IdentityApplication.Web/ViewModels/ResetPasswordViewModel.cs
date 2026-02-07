using System.ComponentModel.DataAnnotations;

namespace IdentityApplication.Web.ViewModels
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage="E posta alanı gereklidir")]
        public string Email { get; set; }
    }
}
