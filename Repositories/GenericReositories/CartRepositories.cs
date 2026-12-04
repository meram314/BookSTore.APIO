using BookSTore.APIO.Data;
using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.GenericRepositories;
using BookSTore.APIO.Repositories.IGenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace BookSTore.APIO.Repositories.GenericReositories
{
    public class CartRepositories : GenericRepositories<Cart>, ICartRepositories
    {
        private readonly ApplicationDbContext _context;

        public CartRepositories(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Book)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }
}