namespace BookSTore.APIO.DTOs.Response
{
    public class CartItemResponseDTO
    {
        public int CartItemId { get; set; }
        public int BookId { get; set; }
        public string BookName { get; set; }
        public string ImageBook { get; set; }
        public decimal Price { get; set; }
    }
}