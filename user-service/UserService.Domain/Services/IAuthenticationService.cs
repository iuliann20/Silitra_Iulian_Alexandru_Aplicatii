using Microsoft.AspNetCore.Http;
using UserService.Domain.Services.Models.Authentication;
using UserService.Domain.Shared;

namespace UserService.Domain.Services
{
    public interface IAuthenticationService
    {
        Result<TokenResponse> IsAuthenticated(TokenModel request);
        Result<AccesToken?> Login(string username, IHttpContextAccessor httpContextAccessor);
    }
}
