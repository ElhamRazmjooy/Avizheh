using NotificationSystem.Application.Notifications.Commands;

namespace NotificationSystem.Application.Notifications.Interfaces
{
    public interface ICreateNotificationHandler
    {
        Task<Guid> Handle(CreateNotificationCommand command);
    }
}
