using BookSTore.APIO.Data;
using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.GenericRepositories;
using BookSTore.APIO.Repositories.IGenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace BookSTore.APIO.Repositories.GenericReositories
{
    public class CartItemRepositories : GenericRepositories<CartItem>, ICartItemRepository
    {
        private readonly ApplicationDbContext _context;

        public CartItemRepositories(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CartItem>> GetCartItemsByCartIdAsync(int cartId)
        {
            return await _context.CartItems
                .Include(ci => ci.Book)
                .Where(ci => ci.CartId == cartId)
                .ToListAsync();
        }

        public async Task<CartItem?> GetCartItemByBookIdAsync(int cartId, int bookId)
        {
            return await _context.CartItems
                .Include(ci => ci.Book)
                .FirstOrDefaultAsync(ci =>
                    ci.CartId == cartId && ci.BookId == bookId);
        }
    }
}