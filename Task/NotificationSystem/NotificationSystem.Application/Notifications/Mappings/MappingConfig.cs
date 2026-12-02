using Mapster;
using NotificationSystem.Application.Notifications.Dtos;
using NotificationSystem.Domain.Domain;

namespace NotificationSystem.Application.Notifications.Mappings
{
    public static class MappingConfig
    { 
        public static void Register(TypeAdapterConfig config)
        {
            config.NewConfig<NotificationDomain, NotificationDto>();
            config.NewConfig<NotificationAttemptDomain, NotificationAttemptDto>();

            config.NewConfig<NotificationDto, NotificationDomain>()
                .ConstructUsing(src => NotificationDomain.Reconstitute(
                    src.Id,
                    src.Title,
                    src.Message,
                    src.Receiver,
                    src.Type,
                    src.Status,
                    src.RetryCount,
                    src.Attempts.Adapt<List<NotificationAttemptDomain>>(config) ?? new List<NotificationAttemptDomain>()
                ));
            config.NewConfig<NotificationAttemptDto, NotificationAttemptDomain>()
                .ConstructUsing(src => NotificationAttemptDomain.Reconstitute(
                    src.Id,
                    src.NotificationId,
                    src.AttemptDate,
                    src.IsSuccessful,
                    src.ErrorMessage
                    ));
        }
    }
}
