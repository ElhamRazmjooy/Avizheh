using Mapster;
using NotificationSystem.API.Requsts;
using NotificationSystem.Application.Notifications.Commands;
using NotificationSystem.Application.Notifications.Queries;

namespace NotificationSystem.API.Mappings
{
    public static class ApiMappingConfig
    {
        public static void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CreateNotificationRequest, CreateNotificationCommand>();
            config.NewConfig<GetAllNotificationsRequest, GetAllNotificationsQuery>();
            config.NewConfig<GetNotificationByIdRequest, GetNotificationByIdQuery>();
        }
    }
}
