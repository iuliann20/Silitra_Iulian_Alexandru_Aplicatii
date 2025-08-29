using Asp.Versioning;
using AutoMapper;
using MassTransit.Mediator;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserService.Abstractions;
using UserService.Application.Commands.Profiles.UpdateProfile;
using UserService.Application.Commands.Security.ChangePassword;
using UserService.Application.Queries.Users.GetById;
using UserService.Contracts.Requests;
using UserService.Infrastructure.Auth;

namespace UserService.Controllers
{
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ProfileController : ApiController
    {
        public ProfileController(ISender sender) : base(sender)
        {
        }

        [HttpGet]
        [ProducesResponseType(typeof(GetUserByIdResponse), 200)]
        public async Task<IActionResult> Get(CancellationToken ct)
        {
            var userId = User.GetUserId();
            var profile = await Sender.Send(new GetProfileQuery(userId), ct);

            return profile.IsSuccess ? Ok(profile.Value) : HandleFailure(profile);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProfileRequest req, CancellationToken ct)
        {
            var userId = User.GetUserId();
            var response = await Sender.Send(new UpdateProfileCommand(userId, req.FirstName, req.LastName, req.Phone), ct);
            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req, CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new ChangePasswordCommand(userId, req.CurrentPassword, req.NewPassword), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }
    }
}
