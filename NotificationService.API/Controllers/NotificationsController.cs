
using Microsoft.AspNetCore.Mvc;
using NotificationService.Application.DTOs.Requests;
using NotificationService.Application.Features.Notifications.GetNotifications;
using NotificationService.Application.Features.Notifications.GetUnreadNotifications;
using NotificationService.Application.Features.Notifications.MarkAsRead;

namespace NotificationService.API.Controllers
{
    [Route("api/notifications")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly GetNotificationsHandler _getNotificationsHandler;
        private readonly GetUnreadNotificationsHandler _getUnreadNotificationsHandler;
        private readonly MarkAsReadHandler _markAsReadHandler;

        public NotificationsController(
            GetNotificationsHandler getNotificationsHandler,
            GetUnreadNotificationsHandler getUnreadNotificationsHandler,
            MarkAsReadHandler markAsReadHandler)
        {
            _getNotificationsHandler = getNotificationsHandler;
            _getUnreadNotificationsHandler = getUnreadNotificationsHandler;
            _markAsReadHandler = markAsReadHandler;
        }

        // GET: api/notifications/customer/1
        [HttpGet("customer/{customerId:int}")]
        public async Task<IActionResult> GetNotifications(int customerId)
        {
            if (customerId <= 0)
            {
                return BadRequest("CustomerId must be greater than zero.");
            }

            var request = new GetNotificationsRequest
            {
                CustomerId = customerId
            };

            var response =
                await _getNotificationsHandler.HandleAsync(request);

            return Ok(response);
        }

        // GET: api/notifications/customer/1/unread
        [HttpGet("customer/{customerId:int}/unread")]
        public async Task<IActionResult> GetUnreadNotifications(int customerId)
        {
            if (customerId <= 0)
            {
                return BadRequest("CustomerId must be greater than zero.");
            }

            var request = new GetUnreadNotificationsRequest
            {
                CustomerId = customerId
            };

            var response =
                await _getUnreadNotificationsHandler.HandleAsync(request);

            return Ok(response);
        }

        // PUT: api/notifications/1/customer/1/read
        [HttpPut("{notificationId:int}/customer/{customerId:int}/read")]
        public async Task<IActionResult> MarkAsRead(
            int notificationId,
            int customerId)
        {
            if (notificationId <= 0 || customerId <= 0)
            {
                return BadRequest(
                    "NotificationId and CustomerId must be greater than zero.");
            }

            var request = new MarkAsReadRequest
            {
                NotificationId = notificationId,
                CustomerId = customerId
            };

            var response =
                await _markAsReadHandler.HandleAsync(request);

            return Ok(response);
        }
    }
}
