using BookSTore.APIO.Data;
using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.GenericRepositories;
using BookSTore.APIO.Repositories.IGenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace BookSTore.APIO.Repositories.GenericReositories
{
    public class OrderItemRepositories : GenericRepositories<OrderItem>, IOrderItemRepositories
    {
        private readonly ApplicationDbContext _context;

        public OrderItemRepositories(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId)
        {
            return await _context.OrderItems
                .Include(oi => oi.Book)
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();
        }
    }
}