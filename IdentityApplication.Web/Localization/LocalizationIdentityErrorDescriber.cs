using Microsoft.AspNetCore.Identity;

namespace IdentityApplication.Web.Localization
{
    public class LocalizationIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DuplicateUserName(string userName)
        {
            return new()
            {
                Code = "DuplicateUserName",
                Description = $"Bu {userName} daha önce başka kullanıcı tarafından alınmıştır"
            };
        }
    }
}
