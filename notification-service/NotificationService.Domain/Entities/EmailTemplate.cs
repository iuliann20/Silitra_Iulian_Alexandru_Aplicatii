using NotificationService.Domain.Primitives;

namespace NotificationService.Domain.Entities
{
    public sealed class EmailTemplate : Entity
    {
        private EmailTemplate() : base(Guid.NewGuid()) { }

        public EmailTemplate(string key, string subjectTemplate, string bodyTemplate, bool isHtml, string? description)
            : base(Guid.NewGuid())
        {
            Key = key;
            SubjectTemplate = subjectTemplate;
            BodyTemplate = bodyTemplate;
            IsHtml = isHtml;
            Description = description;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public string Key { get; private set; } = default!;
        public string SubjectTemplate { get; private set; } = default!;
        public string BodyTemplate { get; private set; } = default!;
        public bool IsHtml { get; private set; }
        public string? Description { get; private set; }
        public DateTime UpdatedAtUtc { get; private set; }

        public void Update(string subject, string body, bool isHtml, string? description)
        {
            SubjectTemplate = subject;
            BodyTemplate = body;
            IsHtml = isHtml;
            Description = description;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }
}
