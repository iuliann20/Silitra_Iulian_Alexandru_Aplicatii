using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Repositories;
using NotificationService.Domain.Services;
using NotificationService.Persistence;
using System.Text.Json;

namespace NotificationService.Infrastructure.Outbox
{
    public sealed class NotificationDispatcher : BackgroundService
    {
        private readonly IServiceProvider _sp;
        private readonly ILogger<NotificationDispatcher> _logger;
        private readonly int _maxAttempts;

        public NotificationDispatcher(IServiceProvider sp, ILogger<NotificationDispatcher> logger, IConfiguration cfg)
        {
            _sp = sp; _logger = logger;
            _maxAttempts = int.TryParse(cfg["Notifications:MaxSendAttempts"], out var m) ? m : 5;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<NotificationServiceDbContext>();
                    var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
                    var templates = scope.ServiceProvider.GetRequiredService<IEmailTemplateRepository>();
                    var renderer = scope.ServiceProvider.GetRequiredService<ITemplateRenderer>();
                    var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                    var batch = await db.Set<Notification>()
                        .Where(n => n.Status == NotificationStatus.Queued && n.Attempts < _maxAttempts)
                        .OrderBy(n => n.CreatedAtUtc)
                        .Take(50)
                        .ToListAsync(stoppingToken);

                    foreach (var n in batch)
                    {
                        try
                        {
                            var t = await templates.GetByKeyAsync(n.TemplateKey, stoppingToken);
                            if (t is null)
                            {
                                n.MarkAttempt($"Template '{n.TemplateKey}' not found.");
                                if (n.Attempts >= _maxAttempts) n.MarkFailed("Max attempts reached: template missing");
                                continue;
                            }

                            var model = JsonSerializer.Deserialize<Dictionary<string, string>>(n.ModelJson) ?? new();
                            var subject = renderer.Render(t.SubjectTemplate, model);
                            var body = renderer.Render(t.BodyTemplate, model);
                            n.MarkRendered(subject, body, t.IsHtml);

                            await emailSender.SendAsync(n.ToEmail, subject, body, t.IsHtml, stoppingToken);
                            n.MarkSent();
                        }
                        catch (Exception ex)
                        {
                            n.MarkAttempt(ex.Message);
                            if (n.Attempts >= _maxAttempts) n.MarkFailed(ex.Message);
                            _logger.LogError(ex, "Failed sending notification {Id}", n.Id);
                        }
                    }

                    if (batch.Count > 0)
                        await uow.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Notification dispatcher loop error");
                }

                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
        }
    }
}
