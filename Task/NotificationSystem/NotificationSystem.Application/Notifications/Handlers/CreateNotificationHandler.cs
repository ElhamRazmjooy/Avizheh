using Mapster;
using Microsoft.Extensions.Options;
using NotificationSystem.Application.Notifications.Commands;
using NotificationSystem.Application.Notifications.Interfaces;
using NotificationSystem.Application.Notifications.Services;
using NotificationSystem.Application.Notifications.Settings;
using NotificationSystem.Domain.Domain;
using NotificationSystem.Domain.Entities;
using NotificationSystem.Domain.Enums;
using NotificationSystem.Domain.Repositories;

namespace NotificationSystem.Application.Notifications.Handlers
{
    public class CreateNotificationHandler(INotificationRepository repository, INotificationDispatcher dispatcher, 
        IOptions<NotificationSettings> options) : ICreateNotificationHandler
    {
        private readonly int maxRetryCount = options.Value.MaxRetryCount;
        public async Task<Guid> Handle(CreateNotificationCommand command)
        {
            var notification = new NotificationDomain(command.Title, command.Message, command.Receiver, command.Type);
            var entity = notification.Adapt<NotificationEntity>();
            await repository.AddAsync(entity);

            while (notification.Status == NotificationStatus.Pending &&
                   notification.RetryCount < maxRetryCount)
            {
                try
                {
                    await dispatcher.DispatchAsync(notification);
                    notification.AddAttempt(true, new NotificationSettings().MaxRetryCount);
                }
                catch (Exception ex)
                {
                    notification.AddAttempt(false, new NotificationSettings().MaxRetryCount, ex.Message);
                }
            }

            entity = notification.Adapt<NotificationEntity>();
            await repository.UpdateAsync(entity);
            return notification.Id;
        }
    }
}