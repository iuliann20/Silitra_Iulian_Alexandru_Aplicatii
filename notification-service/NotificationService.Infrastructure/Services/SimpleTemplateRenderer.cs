using NotificationService.Domain.Services;
using System.Text.RegularExpressions;

namespace NotificationService.Infrastructure.Services
{
    public sealed class SimpleTemplateRenderer : ITemplateRenderer
    {
        private static readonly Regex Token = new(@"\{\{\s*(\w+)\s*\}\}", RegexOptions.Compiled);

        public string Render(string template, IReadOnlyDictionary<string, string> model)
        {
            if (string.IsNullOrEmpty(template)) return string.Empty;

            return Token.Replace(template, m =>
            {
                var key = m.Groups[1].Value;
                return model.TryGetValue(key, out var v) ? v ?? string.Empty : string.Empty;
            });
        }
    }
}
