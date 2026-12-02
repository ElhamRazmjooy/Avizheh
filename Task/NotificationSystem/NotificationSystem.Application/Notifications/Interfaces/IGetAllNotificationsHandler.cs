using NotificationSystem.Application.Notifications.Dtos;
using NotificationSystem.Application.Notifications.Queries;

namespace NotificationSystem.Application.Notifications.Interfaces
{
    public interface IGetAllNotificationsHandler
    {
        Task<IEnumerable<NotificationDto>> Handle(GetAllNotificationsQuery query);
    }
}
