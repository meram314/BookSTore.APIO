namespace BookSTore.APIO.Models
{
    public class Book
    {
        public int BookID { get; set; }
        public string BookName { get; set; }
        public string Description { get; set;}
        public string ImageBook { get; set; }
        public decimal Price { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public decimal? OldPrice { get; set; }
        public int StockQuantity { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsRecommended { get; set; }
        public bool IsFlashSale { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }

    }

