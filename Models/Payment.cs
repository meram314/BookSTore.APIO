namespace BookSTore.APIO.Models
{
     
        public class Payment
        {
            public int Id { get; set; }

            public int OrderId { get; set; }

            public Order Order { get; set; } = null!;

            public decimal Amount { get; set; }

            public PaymentMethod paymentMethod { get; set; } = PaymentMethod.CreditCard;

        public string PaymentStatus { get; set; } = "Pending";

            public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

            public string? TransactionId { get; set; }

            public enum PaymentMethod
            {
            CashOnDelivery,
            CreditCard,
            DebitCard
            }
    

}
}
