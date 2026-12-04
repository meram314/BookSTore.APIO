using BookSTore.APIO.Models;

namespace BookSTore.APIO.Repositories.IGenericRepositories
{
    public interface ICartRepositories : IGenericRepositories<Cart>
    {
        Task<Cart?> GetCartByUserIdAsync(string userId);
    }
}