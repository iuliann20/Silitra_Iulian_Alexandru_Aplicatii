using Microsoft.Extensions.Configuration;
using NotificationService.Domain.Services;
using System.Net;
using System.Net.Mail;

namespace NotificationService.Infrastructure.Services
{
    public sealed class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _cfg;

        public SmtpEmailSender(IConfiguration cfg) => _cfg = cfg;

        public async Task SendAsync(string toEmail, string subject, string body, bool isHtml, CancellationToken ct = default)
        {
            var host = _cfg["Smtp:Host"] ?? throw new InvalidOperationException("Smtp:Host missing");
            var port = int.TryParse(_cfg["Smtp:Port"], out var p) ? p : 25;
            var enableSsl = bool.TryParse(_cfg["Smtp:EnableSsl"], out var ssl) && ssl;
            var user = _cfg["Smtp:User"];
            var pass = _cfg["Smtp:Password"];
            var from = _cfg["Smtp:FromAddress"] ?? "noreply@local";
            var fromName = _cfg["Smtp:FromName"] ?? "Notifications";

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl,
                Credentials = string.IsNullOrWhiteSpace(user) ? CredentialCache.DefaultNetworkCredentials : new NetworkCredential(user, pass)
            };

            using var message = new MailMessage
            {
                From = new MailAddress(from, fromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };

            message.To.Add(toEmail);

            await client.SendMailAsync(message, ct);
        }
    }
}
