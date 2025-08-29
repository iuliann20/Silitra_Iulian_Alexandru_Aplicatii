using Microsoft.AspNetCore.Mvc;
using NotificationService.Domain.Contracts.Request;
using NotificationService.Domain.Contracts.Response;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Repositories;

namespace NotificationService.Controllers
{
    public sealed class NotificationsController : ControllerBase
    {
        private readonly INotificationRepository _notifs;
        private readonly IUnitOfWork _uow;

        public NotificationsController(INotificationRepository notifs, IUnitOfWork uow)
        {
            _notifs = notifs; _uow = uow;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<NotificationDto>), 200)]
        public IActionResult List([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 200);

            var q = _notifs.Query().OrderByDescending(n => n.CreatedAtUtc);
            var total = q.Count();
            var items = q.Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    UserId = n.UserId,
                    ToEmail = n.ToEmail,
                    TemplateKey = n.TemplateKey,
                    Status = n.Status,
                    Attempts = n.Attempts,
                    LastError = n.LastError,
                    CreatedAtUtc = n.CreatedAtUtc,
                    SentAtUtc = n.SentAtUtc
                }).ToList();

            return Ok(new { items, pageNumber, pageSize, total });
        }

        [HttpPost("send-test")]
        public async Task<IActionResult> SendTest([FromBody] SendTestRequest req, CancellationToken ct)
        {
            var modelJson = System.Text.Json.JsonSerializer.Serialize(req.Model ?? new Dictionary<string, string>());
            var n = Notification.Enqueue(null, req.ToEmail, req.TemplateKey, modelJson, req.CorrelationId);
            await _notifs.AddAsync(n, ct);
            await _uow.SaveChangesAsync(ct);
            return Accepted(new { id = n.Id });
        }
    }
}
