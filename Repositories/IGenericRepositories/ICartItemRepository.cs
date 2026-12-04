using BookSTore.APIO.Models;

namespace BookSTore.APIO.Repositories.IGenericRepositories
{
    public interface ICartItemRepository : IGenericRepositories<CartItem>
    {
        Task<IEnumerable<CartItem>> GetCartItemsByCartIdAsync(int cartId);

        Task<CartItem?> GetCartItemByBookIdAsync(int cartId, int bookId);
    }
}