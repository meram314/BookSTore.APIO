using BookSTore.APIO.Data;
using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.GenericRepositories;
using BookSTore.APIO.Repositories.IGenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace BookSTore.APIO.Repositories.GenericReositories
{
    public class OrderRepositories : GenericRepositories<Order>, IOrderRepositories
    {
        private readonly ApplicationDbContext _context;

        public OrderRepositories(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderDetailsAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .Include(o => o.Payments)
                .Include(o => o.PromoCode)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<IEnumerable<Order>> GetOrdersByStatusAsync(Order.OrderStatus status)
        {
            return await _context.Orders
                .Where(o => o.Status == status)
                .ToListAsync();
        }
    }
}