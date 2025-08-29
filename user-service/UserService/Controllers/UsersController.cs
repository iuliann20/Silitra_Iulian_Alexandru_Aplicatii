using Asp.Versioning;
using MediatR;
using UserService.Abstractions;
using Microsoft.AspNetCore.Mvc;
using UserService.Application.Commands.Users.CreateUser;
using UserService.Contracts.Requests;
using UserService.Contracts.Responses;
using Microsoft.AspNetCore.Authorization;
using MassTransit.Mediator;
using UserService.Application.Commands.Roles.AssignRole;
using UserService.Application.Commands.Roles.RevokeRole;
using UserService.Application.Queries.Roles.GetUserRoles;
using UserService.Application.Queries.Users.GetById;

namespace UserService.Controllers
{
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class UsersController : ApiController
    {
        public UsersController(ISender sender) : base(sender)
        {
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest req, CancellationToken ct)
        {
            var result = await Sender.Send(new CreateUserCommand(req.Email, req.Password, req.FirstName, req.LastName, req.Phone), ct);

            return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
        }

        [Authorize]
        [HttpGet("get-by-id/{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
        {
           var response = await Sender.Send(new GetProfileQuery(id), ct);

            return response.IsSuccess? Ok(response.Value) : HandleFailure(response);
        }
    }
}
