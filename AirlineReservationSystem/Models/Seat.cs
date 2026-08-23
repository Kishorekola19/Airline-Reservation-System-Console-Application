namespace AirlineReservationSystem.Models
{
    public enum SeatClass
    {
        Economy,
        PremiumEconomy,
        Business,
        FirstClass
    }

    public class Seat
    {
        public string SeatNumber { get; set; } = string.Empty;
        public SeatClass ClassCategory { get; set; } = SeatClass.Economy;
        public bool IsBooked { get; set; } = false;
        public decimal PriceMultiplier { get; set; } = 1.0m;

        public Seat() { }

        public Seat(string seatNumber, SeatClass classCategory = SeatClass.Economy, decimal priceMultiplier = 1.0m)
        {
            SeatNumber = seatNumber;
            ClassCategory = classCategory;
            PriceMultiplier = priceMultiplier;
            IsBooked = false;
        }

        public override string ToString()
        {
            string status = IsBooked ? "BOOKED" : "AVAILABLE";
            return $"Seat {SeatNumber} ({ClassCategory}) - {status}";
        }
    }
}
