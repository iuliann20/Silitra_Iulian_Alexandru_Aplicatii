using FluentAssertions;
using Newtonsoft.Json;
using PaymentService.IntegrationTests.Configure;
using PaymentService.IntegrationTests.MockData;
using System.Text;
using Xunit;
namespace PaymentService.IntegrationTests.TestController
{
    public class TestControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient httpClient;
        private readonly CustomWebApplicationFactory _factory;
        private const string URL_GET_TEST = "api/v1/Test/getTest";

        public TestControllerIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            httpClient = _factory.CreateClient();
            HelperController.GetToken(factory, httpClient);
        }

        [Fact]
        public void GetTest()
        {
        }
    }
}
