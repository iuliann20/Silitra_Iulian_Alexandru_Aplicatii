namespace NotificationService.Domain.Services
{
    public interface ITemplateRenderer
    {
        string Render(string template, IReadOnlyDictionary<string, string> model);
    }
}
