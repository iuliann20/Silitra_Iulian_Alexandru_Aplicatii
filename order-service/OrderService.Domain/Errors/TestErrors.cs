using OrderService.Domain.Shared;

namespace OrderService.Domain.Errors
{
    public static class TestErrors
    {
        public static readonly Error TestError = new(
           "Test.TestError",
           "This is a test error.");
    }
}
