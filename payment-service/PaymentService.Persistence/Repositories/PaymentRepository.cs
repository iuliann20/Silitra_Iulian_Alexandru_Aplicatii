using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Repositories;

namespace PaymentService.Persistence.Repositories
{
    public sealed class PaymentRepository : IPaymentRepository
    {
        private readonly PaymentServiceDbContext _dbContext;
        public PaymentRepository(PaymentServiceDbContext db) => _dbContext = db;

        public async Task<Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default)
        {
            var payment = await _dbContext.Set<Payment>().FirstOrDefaultAsync(p => p.OrderId == orderId, ct);

            return payment;
        }
        public async Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var payment = await _dbContext.Set<Payment>().FirstOrDefaultAsync(p => p.Id == id, ct);

            return payment;
        }
        public async Task AddAsync(Payment payment, CancellationToken ct = default)
        {
            await _dbContext.Set<Payment>().AddAsync(payment, ct);
        }
    }
}
