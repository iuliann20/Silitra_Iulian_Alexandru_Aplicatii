using Microsoft.AspNetCore.Http;
using NotificationService.Domain.Services.Models.Authentication;
using NotificationService.Domain.Shared;

namespace NotificationService.Domain.Services
{
    public interface IAuthenticationService
    {
        Result<TokenResponse> IsAuthenticated(TokenModel request);
        Result<AccesToken?> Login(string username, IHttpContextAccessor httpContextAccessor);
    }
}
