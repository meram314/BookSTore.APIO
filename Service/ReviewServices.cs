using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.IGenericRepositories;
using BookSTore.APIO.Services.IServices;

namespace BookSTore.APIO.Services
{
    public class ReviewServices : IReviewService
    {
        private readonly IReviewRepositories _reviewRepository;

        public ReviewServices(IReviewRepositories reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<IEnumerable<Review>> GetAllReviewsAsync()
        {
            return await _reviewRepository.GetAllAsync();
        }

        public async Task<Review?> GetReviewByIdAsync(int id)
        {
            return await _reviewRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Review>> GetReviewsByBookIdAsync(int bookId)
        {
            return await _reviewRepository.GetReviewsByBookIdAsync(bookId);
        }

        public async Task<IEnumerable<Review>> GetReviewsByUserIdAsync(string userId)
        {
            return await _reviewRepository.GetReviewsByUserIdAsync(userId);
        }

        public async Task AddReviewAsync(Review review)
        {
            await _reviewRepository.AddAsync(review);
            await _reviewRepository.SaveChangesAsync();
        }

        public async Task UpdateReviewAsync(Review review)
        {
            _reviewRepository.UpdateAsync(review);
            await _reviewRepository.SaveChangesAsync();
        }

        public async Task DeleteReviewAsync(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);

            if (review == null)
                throw new Exception("Review not found.");

            _reviewRepository.DeleteAsync(review);
            await _reviewRepository.SaveChangesAsync();
        }
    }
}