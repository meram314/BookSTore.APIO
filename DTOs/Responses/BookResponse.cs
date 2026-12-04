namespace BookSTore.APIO.DTOs.Response
{
    public class BookResponse
    {
        public int BookID { get; set; }
        public string BookName { get; set; }
        public string Description { get; set; }
        public string ImageBook { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int StockQuantity { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsRecommended { get; set; }
        public bool IsFlashSale { get; set; }

        public int AuthorId { get; set; }
        public string AuthorName { get; set; }

        public int CategoryId { get; set; }
        public string CategoryTitle { get; set; }
    }
}
