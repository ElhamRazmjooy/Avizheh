using Mapster;
using Microsoft.AspNetCore.Mvc;
using NotificationSystem.API.Requsts;
using NotificationSystem.Application.Notifications.Commands;
using NotificationSystem.Application.Notifications.Interfaces;
using NotificationSystem.Application.Notifications.Queries;

namespace NotificationSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController(ICreateNotificationHandler handler,
        IGetNotificationByIdHandler getHandler,
        IGetAllNotificationsHandler getAllHandler) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreateNotificationRequest request)
        {
            var command = request.Adapt<CreateNotificationCommand>();
            var id = await handler.Handle(command);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var request = new GetNotificationByIdRequest { Id = id };
            var query = request.Adapt<GetNotificationByIdQuery>();
            var notification = await getHandler.Handle(query);
            return notification == null ? NotFound() : Ok(notification);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllNotificationsRequest request)
        { 
            var query = request.Adapt<GetAllNotificationsQuery>();
            var notifications = await getAllHandler.Handle(query);
            return Ok(notifications);
        }
    }
}
