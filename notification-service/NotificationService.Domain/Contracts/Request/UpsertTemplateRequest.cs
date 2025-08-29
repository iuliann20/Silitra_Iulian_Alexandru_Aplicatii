namespace NotificationService.Domain.Contracts.Request
{
    public sealed class UpsertTemplateRequest
    {
        public string SubjectTemplate { get; set; } = default!;
        public string BodyTemplate { get; set; } = default!;
        public bool IsHtml { get; set; } = true;
        public string? Description { get; set; }
    }
}
