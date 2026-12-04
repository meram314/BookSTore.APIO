namespace BookSTore.APIO.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string AuthorName { get; set; }
        public string? Biography { get; set; }
        public string imageUrl { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
