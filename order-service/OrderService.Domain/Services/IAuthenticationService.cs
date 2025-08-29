using Microsoft.AspNetCore.Http;
using OrderService.Domain.Services.Models.Authentication;
using OrderService.Domain.Shared;

namespace OrderService.Domain.Services
{
    public interface IAuthenticationService
    {
        Result<TokenResponse> IsAuthenticated(TokenModel request);
        Result<AccesToken?> Login(string username, IHttpContextAccessor httpContextAccessor);
    }
}
