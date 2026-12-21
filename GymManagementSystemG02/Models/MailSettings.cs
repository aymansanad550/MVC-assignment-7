namespace GymManagementSystemG02.Models
{
    /// <summary>
    /// Session 07 - Sending Email. Bound from the "MailSettings" section of appsettings.json
    /// through the Options pattern. The Password is deliberately empty in appsettings.json and
    /// comes from user-secrets (dotnet user-secrets set "MailSettings:Password" "..."), so the
    /// Gmail app password is never pushed to GitHub.
    /// </summary>
    public class MailSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
