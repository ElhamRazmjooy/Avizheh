using Mapster;
using NotificationSystem.Application.Notifications.Dtos;
using NotificationSystem.Application.Notifications.Queries;
using NotificationSystem.Domain.Repositories;

namespace NotificationSystem.Application.Notifications.Handlers
{
    public class GetNotificationByIdHandler(INotificationRepository repository)
    {
        public async Task<NotificationDto> Handle(GetNotificationByIdQuery query)
        { 
            var notification = await repository.GetByIdAsync(query.Id);
            if (notification is null) return null;
            return notification.Adapt<NotificationDto>();
        }
    }
}