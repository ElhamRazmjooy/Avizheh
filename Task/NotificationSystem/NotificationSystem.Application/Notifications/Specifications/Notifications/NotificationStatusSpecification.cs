using NotificationSystem.Domain.Entities;
using NotificationSystem.Domain.Enums;

namespace NotificationSystem.Domain.Specifications
{
    public class NotificationStatusSpecification : Specification<NotificationEntity>
    {
        public NotificationStatusSpecification(NotificationStatus status) 
            : base(notification => notification.Status == status)
        {
        }
    }
}
