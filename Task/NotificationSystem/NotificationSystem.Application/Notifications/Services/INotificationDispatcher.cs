using NotificationSystem.Domain.Domain;

namespace NotificationSystem.Application.Notifications.Services
{
    public interface INotificationDispatcher
    { 
        Task DispatchAsync(NotificationDomain notification);
    }
}

 
