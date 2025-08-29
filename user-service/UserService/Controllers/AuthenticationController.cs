using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Abstractions;
using UserService.Application.Commands.Auth.Login;
using UserService.Application.Commands.Auth.Refresh;
using UserService.Contracts.Requests;
using UserService.Contracts.Responses;
using UserService.Domain.Services;

namespace UserService.Controllers
{
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthenticationController : ApiController
    {
        private readonly IAuthenticationService _authenticateService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthenticationController(ISender sender, IAuthenticationService authenticateService, IHttpContextAccessor httpContextAccessor) : base(sender)
        {
            _authenticateService = authenticateService;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        public async Task<IActionResult> Login([FromBody] LoginRequest req, CancellationToken ct)
        {
            var response =
               await Sender.Send(new LoginCommand(req.Email, req.Password), ct);

            return Ok(new AuthResponse
            {
                AccessToken = response.Value.accessToken,
                AccessTokenExpiresAtUtc = response.Value.accessExpiresAt,
                RefreshToken = response.Value.refreshToken,
                RefreshTokenExpiresAtUtc = response.Value.refreshExpiresAt
            });
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest req, CancellationToken ct)
        {
            var response =
                await Sender.Send(new RefreshTokenCommand(req.UserId, req.RefreshToken), ct);

            return Ok(new AuthResponse
            {
                AccessToken = response.Value.accessToken,
                AccessTokenExpiresAtUtc = response.Value.accessExpiresAt,
                RefreshToken = response.Value.refreshToken,
                RefreshTokenExpiresAtUtc = response.Value.refreshExpiresAt
            });
        }
    }
}
