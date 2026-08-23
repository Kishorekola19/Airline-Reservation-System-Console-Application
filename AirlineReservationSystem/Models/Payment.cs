using System;

namespace AirlineReservationSystem.Models
{
    public enum PaymentMethod
    {
        CreditCard,
        DebitCard,
        PayPal,
        BankTransfer
    }

    public class Payment
    {
        public string PaymentId { get; set; } = string.Empty;
        public string BookingReference { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public DateTime TransactionDate { get; set; }
        public bool IsSuccessful { get; set; }

        public Payment() { }

        public Payment(string paymentId, string bookingReference, decimal amount, PaymentMethod method)
        {
            PaymentId = paymentId;
            BookingReference = bookingReference;
            Amount = amount;
            Method = method;
            TransactionDate = DateTime.Now;
            IsSuccessful = true;
        }

        public override string ToString()
        {
            return $"Payment #{PaymentId} | Amount: ${Amount:F2} | Method: {Method} | Date: {TransactionDate:yyyy-MM-dd HH:mm}";
        }
    }
}
