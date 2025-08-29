using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using PaymentService.Domain.Services;
using PaymentService.Domain.Services.Models.Authentication;
using PaymentService.Domain.Shared.Settings;
using System.Net.Http.Headers;
using System.Text;

namespace PaymentService.IntegrationTests.Configure
{
    public class HelperController
    {
        private const string URL_TOKEN = "api/v1/Authentication/token";

        public static void GetToken(CustomWebApplicationFactory factory, HttpClient httpClient)
        {
        }
    }
}
