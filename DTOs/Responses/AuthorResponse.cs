namespace BookSTore.APIO.DTOs.Response
{
    public class AuthorResponseDTO
    {
        public int AuthorId { get; set; }
        public string AuthorName { get; set; }
        public string? Biography { get; set; }
        public string imageUrl { get; set; }
    }
}