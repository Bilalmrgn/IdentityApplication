using Microsoft.AspNetCore.Identity;

namespace IdentityApplication.Web.Models
{
    public class User : IdentityUser
    {
        //prop id,name,email,phonenumber gibi alanları yazmadık çünkü bunlar identity user da vardı
        public string City { get; set; }
    }
}
