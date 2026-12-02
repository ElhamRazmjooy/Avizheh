using NotificationSystem.Application.Notifications.Dtos;
using NotificationSystem.Application.Notifications.Queries;

namespace NotificationSystem.Application.Notifications.Interfaces
{
    public interface IGetNotificationByIdHandler
    {
        Task<NotificationDto> Handle(GetNotificationByIdQuery query);
    }
}
