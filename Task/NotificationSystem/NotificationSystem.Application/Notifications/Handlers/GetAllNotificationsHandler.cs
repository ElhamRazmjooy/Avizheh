using Mapster;
using NotificationSystem.Application.Notifications.Dtos;
using NotificationSystem.Application.Notifications.Interfaces;
using NotificationSystem.Application.Notifications.Queries;
using NotificationSystem.Domain.Entities;
using NotificationSystem.Domain.Repositories;
using NotificationSystem.Domain.Specifications;

namespace NotificationSystem.Application.Notifications.Handlers
{
    public class GetAllNotificationsHandler(INotificationRepository repository) : IGetAllNotificationsHandler
    {
        public async Task<IEnumerable<NotificationDto>> Handle(GetAllNotificationsQuery query)
        {
            Specification<NotificationEntity> ? specification = null;
            if (query.Status.HasValue)
            {
                specification = new NotificationStatusSpecification(query.Status.Value);
            }
            if (query.MaxRetryCount.HasValue)
            {
                var retryCountSpecification = new NotificationRetryCountSpecification(query.MaxRetryCount.Value);
                specification = specification == null ? retryCountSpecification 
                    : specification.And(retryCountSpecification);
            }
            var notifications = await repository.GetAllAsync(specification);
            return notifications.Adapt<IEnumerable<NotificationDto>>();
        }
    }
}