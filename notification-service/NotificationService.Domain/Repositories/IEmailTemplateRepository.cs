using NotificationService.Domain.Entities;

namespace NotificationService.Domain.Repositories
{
    public interface IEmailTemplateRepository
    {
        Task<EmailTemplate?> GetByKeyAsync(string key, CancellationToken ct = default);
        Task UpsertAsync(EmailTemplate template, CancellationToken ct = default);
        IQueryable<EmailTemplate> Query();
    }
}
