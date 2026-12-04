using BookSTore.APIO.Models;

namespace BookSTore.APIO.Repositories.IGenericRepositories
{
    public interface IOrderRepositories : IGenericRepositories<Order>
    {
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId);

        Task<Order?> GetOrderDetailsAsync(int orderId);

        Task<IEnumerable<Order>> GetOrdersByStatusAsync(Order.OrderStatus status);
    }
}