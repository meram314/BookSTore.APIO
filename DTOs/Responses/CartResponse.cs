using BookSTore.APIO.DTOs.Response;

namespace BookSTore.APIO.DTOs.Response
{
    public class CartResponse
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<CartItemResponseDTO> CartItems { get; set; }
            = new List<CartItemResponseDTO>();
    }
}