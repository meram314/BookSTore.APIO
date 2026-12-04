namespace BookSTore.APIO.DTOs.Request
{
    public class ReviewRequest
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public int BookId { get; set; }
    }
}