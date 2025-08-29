namespace NotificationService.Domain.Contracts.Response
{
    public sealed class EmailTemplateDto
    {
        public string Key { get; init; } = default!;
        public string SubjectTemplate { get; init; } = default!;
        public string BodyTemplate { get; init; } = default!;
        public bool IsHtml { get; init; }
        public string? Description { get; init; }
        public DateTime UpdatedAtUtc { get; init; }
    }
}
