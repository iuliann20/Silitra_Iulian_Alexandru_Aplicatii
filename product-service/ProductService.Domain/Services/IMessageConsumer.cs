namespace ProductService.Domain.Services
{
    public interface IMessageConsumer
    {
        Task<bool> HandleMessageAsync<T>(T message, CancellationToken cancellationToken = default) where T : class;
    }
}
