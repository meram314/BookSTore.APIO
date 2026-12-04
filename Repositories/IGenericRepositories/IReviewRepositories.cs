using BookSTore.APIO.Models;

namespace BookSTore.APIO.Repositories.IGenericRepositories
{
    public interface IReviewRepositories : IGenericRepositories<Review>
    {
        Task<IEnumerable<Review>> GetReviewsByBookIdAsync(int bookId);

        Task<IEnumerable<Review>> GetReviewsByUserIdAsync(string userId);
    }
}