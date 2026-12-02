using NotificationSystem.Domain.Domain;

namespace NotificationSystem.Application.Notifications.Services
{
    public class NotificationDispatcher(IEnumerable<INotificationSender> senders) : INotificationDispatcher
    {
        public async Task DispatchAsync(NotificationDomain notification)
        { 
            var sender = senders.SingleOrDefault(x => x.Type == notification.Type);
            if (sender == null)
                throw new InvalidOperationException($"No Sender Found for {notification.Type}");
            await sender.SendAsync(notification);
        }
    }
}

 
