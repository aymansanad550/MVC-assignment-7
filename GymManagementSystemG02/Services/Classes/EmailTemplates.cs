namespace GymManagementSystemG02.Services.Classes
{
    /// <summary>
    /// Session 07 - the HTML bodies. Keeping them here means the controller builds a link and
    /// calls one method, instead of carrying a wall of markup inside AccountController.
    /// </summary>
    public static class EmailTemplates
    {
        public static string ResetPassword(string fullName, string resetLink)
        {
            var name = string.IsNullOrWhiteSpace(fullName) ? "there" : fullName;

            return $@"<div style=""font-family:'Plus Jakarta Sans',Segoe UI,Arial,sans-serif;max-width:560px;margin:0 auto;padding:24px;color:#101828;"">
  <div style=""font-size:13px;letter-spacing:2px;font-weight:700;color:#4f46e5;text-transform:uppercase;"">Route Gym Management</div>
  <h2 style=""margin:12px 0 8px;"">Reset your password</h2>
  <p style=""line-height:1.6;"">Hi {name}, we got a request to reset the password of your staff account. Click the button below to choose a new one.</p>
  <p style=""margin:24px 0;"">
    <a href=""{resetLink}"" style=""background:#4f46e5;color:#ffffff;text-decoration:none;padding:12px 22px;border-radius:10px;font-weight:600;display:inline-block;"">Reset password</a>
  </p>
  <p style=""line-height:1.6;font-size:14px;color:#475467;"">The link works once and expires in 24 hours. If you did not ask for it, you can ignore this email and your password stays the same.</p>
</div>";
        }
    }
}
