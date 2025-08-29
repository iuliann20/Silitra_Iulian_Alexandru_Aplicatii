using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Repositories;

namespace NotificationService.Persistence.Repositories
{
    public sealed class EmailTemplateRepository : IEmailTemplateRepository
    {
        private readonly NotificationServiceDbContext _dbContext;
        public EmailTemplateRepository(NotificationServiceDbContext db) => _dbContext = db;

        public Task<EmailTemplate?> GetByKeyAsync(string key, CancellationToken ct = default) =>
            _dbContext.Set<EmailTemplate>().FirstOrDefaultAsync(t => t.Key == key, ct);

        public async Task UpsertAsync(EmailTemplate template, CancellationToken ct = default)
        {
            var existing = await _dbContext.Set<EmailTemplate>().FirstOrDefaultAsync(t => t.Key == template.Key, ct);
            if (existing is null)
            {
                await _dbContext.Set<EmailTemplate>().AddAsync(template, ct);
            }
            else
            {
                existing.Update(template.SubjectTemplate, template.BodyTemplate, template.IsHtml, template.Description);
            }
        }

        public IQueryable<EmailTemplate> Query() => _dbContext.Set<EmailTemplate>().AsQueryable();
    }
}
