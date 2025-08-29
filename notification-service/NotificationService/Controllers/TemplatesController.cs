using MediatR;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Abstractions;
using NotificationService.Domain.Contracts.Request;
using NotificationService.Domain.Contracts.Response;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Repositories;

namespace NotificationService.Controllers
{
    public class TemplatesController : ControllerBase
    {
        private readonly IEmailTemplateRepository _repo;
        private readonly IUnitOfWork _uow;
        public TemplatesController(IEmailTemplateRepository repo, IUnitOfWork uow)
        {
            _repo = repo;
            _uow = uow;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<EmailTemplateDto>), 200)]
        public IActionResult List() =>
        Ok(_repo.Query().Select(t => new EmailTemplateDto
        {
            Key = t.Key,
            SubjectTemplate = t.SubjectTemplate,
            BodyTemplate = t.BodyTemplate,
            IsHtml = t.IsHtml,
            Description = t.Description,
            UpdatedAtUtc = t.UpdatedAtUtc
        }).ToList());

        [HttpGet("{key}")]
        [ProducesResponseType(typeof(EmailTemplateDto), 200)]
        public async Task<IActionResult> Get([FromRoute] string key, CancellationToken ct)
        {
            var t = await _repo.GetByKeyAsync(key, ct) ?? throw new InvalidOperationException("Template not found.");
            return Ok(new EmailTemplateDto
            {
                Key = t.Key,
                SubjectTemplate = t.SubjectTemplate,
                BodyTemplate = t.BodyTemplate,
                IsHtml = t.IsHtml,
                Description = t.Description,
                UpdatedAtUtc = t.UpdatedAtUtc
            });
        }

        [HttpPut("{key}")]
        public async Task<IActionResult> Upsert([FromRoute] string key, [FromBody] UpsertTemplateRequest req, CancellationToken ct)
        {
            var t = new EmailTemplate(key, req.SubjectTemplate, req.BodyTemplate, req.IsHtml, req.Description);
            await _repo.UpsertAsync(t, ct);
            await _uow.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}
