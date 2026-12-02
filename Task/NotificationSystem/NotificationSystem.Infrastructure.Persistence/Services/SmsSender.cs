using NotificationSystem.Application.Notifications.Services;
using NotificationSystem.Domain.Domain;
using NotificationSystem.Domain.Enums;

namespace NotificationSystem.Infrastructure.Sender.Services
{
    public class SmsSender : INotificationSender
    {
        public NotificationType Type => NotificationType.Sms;

        public async Task SendAsync(NotificationDomain notification)
        {
            await Task.CompletedTask;
            Console.WriteLine($"SMS Sent to {notification.Receiver} : {notification.Message}");
        }
    }
}
