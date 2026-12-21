namespace GymManagementSystemG02.Models
{
    /// <summary>Session 07 - the data our app hands to MailService: who, what subject, which HTML body.</summary>
    public class Email
    {
        public string To { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
}
