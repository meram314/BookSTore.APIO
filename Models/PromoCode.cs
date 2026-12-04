namespace BookSTore.APIO.Models
{
        public class PromoCode
        {
            public int Id { get; set; }

            public string Code { get; set; } = string.Empty;

            public string? Description { get; set; }

            public DiscountType discountType { get; set; }

            public decimal DiscountValue { get; set; }

            public decimal? MaxDiscountAmount { get; set; }

            public decimal MinimumOrderAmount { get; set; }

            public DateTime StartDate { get; set; }

            public DateTime ExpiryDate { get; set; }

            public bool IsActive { get; set; } = true;

            public int? UsageLimit { get; set; }

            public int UsedCount { get; set; }

        public enum DiscountType
        {
            Percentage,
            FixedAmount
        }

    }
}
