using BookSTore.APIO.Models;

namespace BookSTore.APIO.Services.IServices
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetAllReviewsAsync();

        Task<Review?> GetReviewByIdAsync(int id);

        Task<IEnumerable<Review>> GetReviewsByBookIdAsync(int bookId);

        Task<IEnumerable<Review>> GetReviewsByUserIdAsync(string userId);

        Task AddReviewAsync(Review review);

        Task UpdateReviewAsync(Review review);

        Task DeleteReviewAsync(int id);
    }
}