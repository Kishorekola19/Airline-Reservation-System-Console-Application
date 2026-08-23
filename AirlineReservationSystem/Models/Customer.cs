using System.Collections.Generic;

namespace AirlineReservationSystem.Models
{
    public class Customer : User
    {
        public string PassportNumber { get; set; } = string.Empty;
        public List<Booking> Bookings { get; set; } = new List<Booking>();

        public Customer() { }

        public Customer(int userId, string name, string email, string phone, string passportNumber, string password = "Password123")
            : base(userId, name, email, phone, password)
        {
            PassportNumber = passportNumber;
        }

        public override string ToString()
        {
            return $"Customer #{UserId}: {Name} ({Email}) | Passport: {PassportNumber}";
        }
    }
}
