namespace NotificationService.Domain.Contracts.Request
{
    public sealed class SendTestRequest
    {
        public string ToEmail { get; set; } = default!;
        public string TemplateKey { get; set; } = default!;
        public Dictionary<string, string> Model { get; set; } = new();
        public string? CorrelationId { get; set; }
    }
}
