using NotificationSystem.Domain.Entities;

namespace NotificationSystem.Domain.Specifications
{
    public class NotificationRetryCountSpecification : Specification<NotificationEntity>
    {
        public NotificationRetryCountSpecification(int maxRetryCount)
            : base(notification => notification.RetryCount < maxRetryCount)
        {
            AddOrderByDescending(notification => notification.RetryCount);
        }
    }
}
