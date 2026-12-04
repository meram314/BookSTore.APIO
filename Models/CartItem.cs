namespace BookSTore.APIO.Models
{
    public class CartItem
    {
        public int CartItemId { get; set; }
        public int CartId { get; set; }
        public Book Book { get; set; } = null;
        public int BookId { get; set; }
        public Cart Cart { get; set; } = null;
        public int Quantity { get; set; } = 1;
    }
}
