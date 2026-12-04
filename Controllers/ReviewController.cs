using BookSTore.APIO.Models;
using BookSTore.APIO.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace BookSTore.APIO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            return Ok(reviews);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetReviewById(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);

            if (review == null)
                return NotFound("Review not found.");

            return Ok(review);
        }

        [HttpGet("book/{bookId:int}")]
        public async Task<IActionResult> GetReviewsByBookId(int bookId)
        {
            var reviews = await _reviewService.GetReviewsByBookIdAsync(bookId);
            return Ok(reviews);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetReviewsByUserId(string userId)
        {
            var reviews = await _reviewService.GetReviewsByUserIdAsync(userId);
            return Ok(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(Review review)
        {
            await _reviewService.AddReviewAsync(review);
            return Ok("Review added successfully.");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateReview(int id, Review review)
        {
            var existingReview = await _reviewService.GetReviewByIdAsync(id);

            if (existingReview == null)
                return NotFound("Review not found.");

            review.RatingId = id;

            await _reviewService.UpdateReviewAsync(review);

            return Ok("Review updated successfully.");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);

            if (review == null)
                return NotFound("Review not found.");

            await _reviewService.DeleteReviewAsync(id);

            return Ok("Review deleted successfully.");
        }
    }
}