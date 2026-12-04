namespace BookSTore.APIO.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Title { get; set; }
        public string Descrition { get; set; }
        public ICollection<Book> Bookks { get; set; } = new List<Book>();
    }
}
