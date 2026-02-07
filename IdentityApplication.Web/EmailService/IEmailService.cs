namespace IdentityApplication.Web.EmailService
{
    public interface IEmailService
    {
        Task SendResetPasswordEmail(string resetEmailLink, string ToEmail);
    }
}
