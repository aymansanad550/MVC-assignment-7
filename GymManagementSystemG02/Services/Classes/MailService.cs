using GymManagementSystemG02.Models;
using GymManagementSystemG02.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace GymManagementSystemG02.Services.Classes
{
    /// <summary>
    /// Session 07 - Sending Email.
    /// MimeMessage is the letter, MailKit's SmtpClient is the postman:
    /// connect to smtp.gmail.com on 587, STARTTLS to encrypt the line, authenticate with the
    /// Gmail app password, hand over the message, disconnect.
    /// A mail failure must never break the page the user is on (the reset flow still has to show
    /// "check your inbox"), so the exception is logged instead of thrown.
    /// </summary>
    public class MailService : IMailService
    {
        private readonly MailSettings _mailSettings;
        private readonly ILogger<MailService> _logger;

        public MailService(IOptions<MailSettings> mailSettings, ILogger<MailService> logger)
        {
            _mailSettings = mailSettings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(Email email, CancellationToken ct = default)
        {
            var message = new MimeMessage();

            // From: display name + address
            message.From.Add(new MailboxAddress(_mailSettings.SenderName, _mailSettings.SenderEmail));

            // To: parsed from the string we were given
            message.To.Add(MailboxAddress.Parse(email.To));

            message.Subject = email.Subject;

            // Body: HTML, so the reset button renders in the inbox
            message.Body = new TextPart(TextFormat.Html) { Text = email.Body };

            using var smtp = new SmtpClient();

            try
            {
                await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls, ct);
                await smtp.AuthenticateAsync(_mailSettings.SenderEmail, _mailSettings.Password, ct);
                await smtp.SendAsync(message, ct);
                await smtp.DisconnectAsync(true, ct);

                _logger.LogInformation("[Mail] Sent '{Subject}' to {To}.", email.Subject, email.To);
            }
            catch (Exception ex)
            {
                // No app password configured, Gmail refused the login, no network...
                _logger.LogError(ex, "[Mail] Could not send '{Subject}' to {To}.", email.Subject, email.To);
            }
        }
    }
}
