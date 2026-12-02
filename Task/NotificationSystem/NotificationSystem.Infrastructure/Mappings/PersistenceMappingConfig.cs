using Mapster;
using NotificationSystem.Domain.Domain;
using NotificationSystem.Domain.Entities;

namespace NotificationSystem.Infrastructure.Persistence.Mappings
{
    public static class PersistenceMappingConfig
    { 
        public static void Register(TypeAdapterConfig config)
        {
            config.NewConfig<NotificationDomain, NotificationEntity>();
            config.NewConfig<NotificationAttemptDomain, NotificationAttemptEntity>();

            config.NewConfig<NotificationEntity, NotificationDomain>()
                .ConstructUsing(src => NotificationDomain.Reconstitute(
                    src.Id,
                    src.Title,
                    src.Message,
                    src.Receiver,
                    src.Type,
                    src.Status,
                    src.RetryCount,
                    src.Attempts.Adapt<List<NotificationAttemptDomain>>(config)
                        ?? new List<NotificationAttemptDomain>()
                    )
                );
            config.NewConfig<NotificationAttemptEntity, NotificationAttemptDomain>()
                .ConstructUsing(src => NotificationAttemptDomain.Reconstitute(
                    src.Id,
                    src.NotificationId,
                    src.AttemptDate,
                    src.IsSuccessful,
                    src.ErrorMessage
                    )
                );
        }
    }
}
