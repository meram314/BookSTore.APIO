using BookSTore.APIO.Models;

namespace BookSTore.APIO.Repositories.IGenericRepositories
{
    public interface IPaymentRepositories : IGenericRepositories<Payment>
    {
        Task<IEnumerable<Payment>> GetPaymentsByOrderIdAsync(int orderId);

        Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId);
    }
}