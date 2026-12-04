namespace BookSTore.APIO.DTOs.Requests
{
    public class BookRequest
    {
        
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
            public int CategoryId { get; set; }
        }
    }


