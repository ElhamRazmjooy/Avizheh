using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using NotificationSystem.Application.Notifications.Services;
using NotificationSystem.Domain.Domain;
using NotificationSystem.Domain.Enums;
using NotificationSystem.Infrastructure.Sender.Settings;

namespace NotificationSystem.Infrastructure.Sender.Services
{
    public class EmailSender(IOptions<EmailSettings> options) : INotificationSender
    {
        private readonly EmailSettings settings = options.Value;
        public NotificationType Type => NotificationType.Email;

        public async Task SendAsync(NotificationDomain notification)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(notification.Receiver));
            email.Subject = notification.Title;
            email.Body = new TextPart("plain")
            {
                Text = notification.Message
            };
            using var client = new SmtpClient();
            var security = settings.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None;
            await client.ConnectAsync(settings.Host, settings.Port, security);
            await client.AuthenticateAsync(settings.Username, settings.Password);
            await client.SendAsync(email);
            await client.DisconnectAsync(true);
        }
    }
}
