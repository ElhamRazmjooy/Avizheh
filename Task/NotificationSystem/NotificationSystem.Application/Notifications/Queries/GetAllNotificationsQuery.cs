using NotificationSystem.Domain.Enums;

namespace NotificationSystem.Application.Notifications.Queries
{
    public class GetAllNotificationsQuery
    {
        public NotificationStatus? Status { get; set; }
        public int? MaxRetryCount { get; set; }
    }
}
