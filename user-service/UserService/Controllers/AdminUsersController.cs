using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Abstractions;
using UserService.Application.Commands.Admin.ActivateUser;
using UserService.Application.Commands.Admin.DeactivateUser;
using UserService.Application.Commands.Roles.AssignRole;
using UserService.Application.Commands.Roles.RevokeRole;
using UserService.Application.Queries.Admin.GetUserById;
using UserService.Application.Queries.Admin.SearchUsers;
using UserService.Application.Queries.Roles.GetUserRoles;
using UserService.Contracts.Requests;
using UserService.Domain.Shared.Request;

namespace UserService.Controllers
{
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AdminUsersController : ApiController
    {
        public AdminUsersController(ISender sender) : base(sender)
        {
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("by-id/{id:guid}")]
        [ProducesResponseType(typeof(UserAdminDto), 200)]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await Sender.Send(new GetUserByIdQuery(id), ct);

            return response.IsSuccess ? Ok(response.Value) : HandleFailure(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("search")]
        [ProducesResponseType(typeof(PagedResult<UserAdminDto>), 200)]
        public async Task<IActionResult> Search([FromBody] SearchUsersRequest req, CancellationToken ct)
        {
            var response = await Sender.Send(new SearchUsersQuery(req), ct);

            return response.IsSuccess ? Ok(response.Value) : HandleFailure(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("deactivate/{id:guid}")]
        public async Task<IActionResult> Deactivate([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await Sender.Send(new DeactivateUserCommand(id), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("activate/{id:guid}")]
        public async Task<IActionResult> Activate([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await Sender.Send(new ActivateUserCommand(id), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("roles/{id:guid}")]
        public async Task<IActionResult> AssignRole([FromRoute] Guid id, [FromBody] AssignRoleRequest req, CancellationToken ct)
        {
            await Sender.Send(new AssignRoleCommand(id, req.RoleName), ct);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("roles/{roleName}/{id:guid}")]
        public async Task<IActionResult> RevokeRole([FromRoute] Guid id, [FromRoute] string roleName, CancellationToken ct)
        {
            var response = await Sender.Send(new RevokeRoleCommand(id, roleName), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("roles/{id:guid}")]
        public async Task<ActionResult<IReadOnlyList<string>>> GetRoles([FromRoute] Guid id, CancellationToken ct)
        {
            var roles = await Sender.Send(new GetUserRolesQuery(id), ct);
            return Ok(roles);
        }
    }
}
