using NotificationService.Domain.Enums;
using NotificationService.Domain.Events.Notification;
using NotificationService.Domain.Primitives;

namespace NotificationService.Domain.Entities
{
    public sealed class Notification : AggregateRoot
    {
        private Notification() : base(Guid.NewGuid()) { }

        private Notification(Guid? userId, string toEmail, string templateKey, string modelJson, string? correlationId)
            : base(Guid.NewGuid())
        {
            UserId = userId;
            ToEmail = toEmail;
            TemplateKey = templateKey;
            ModelJson = modelJson;
            CorrelationId = correlationId;
            Status = NotificationStatus.Queued;
            CreatedAtUtc = DateTime.UtcNow;
            UpdatedAtUtc = CreatedAtUtc;
        }

        public static Notification Enqueue(Guid? userId, string toEmail, string templateKey, string modelJson, string? correlationId = null)
            => new(userId, toEmail, templateKey, modelJson, correlationId);

        public Guid? UserId { get; private set; }
        public string ToEmail { get; private set; } = default!;
        public string TemplateKey { get; private set; } = default!;
        public string ModelJson { get; private set; } = default!;
        public string? SubjectRendered { get; private set; }
        public string? BodyRendered { get; private set; }
        public bool IsHtml { get; private set; }
        public NotificationStatus Status { get; private set; }
        public int Attempts { get; private set; }
        public string? LastError { get; private set; }
        public string? CorrelationId { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime UpdatedAtUtc { get; private set; }
        public DateTime? SentAtUtc { get; private set; }

        public void MarkAttempt(string? error = null)
        {
            Attempts++;
            LastError = error;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void MarkRendered(string subject, string body, bool isHtml)
        {
            SubjectRendered = subject;
            BodyRendered = body;
            IsHtml = isHtml;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void MarkSent()
        {
            Status = NotificationStatus.Sent;
            SentAtUtc = DateTime.UtcNow;
            UpdatedAtUtc = SentAtUtc.Value;
            RaiseDomainEvent(new NotificationSentDomainEvent(Id, UserId, ToEmail, TemplateKey, CorrelationId, SentAtUtc.Value));
        }

        public void MarkFailed(string error)
        {
            Status = NotificationStatus.Failed;
            LastError = error;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }

}
