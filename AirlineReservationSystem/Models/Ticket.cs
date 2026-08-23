using System;

namespace AirlineReservationSystem.Models
{
    public class Ticket
    {
        public string TicketNumber { get; set; } = string.Empty;
        public string BookingReference { get; set; } = string.Empty;
        public string PassengerName { get; set; } = string.Empty;
        public string PassportNumber { get; set; } = string.Empty;
        public string FlightNumber { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string SeatNumbers { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public DateTime IssueDate { get; set; } = DateTime.Now;

        public Ticket() { }

        public Ticket(string ticketNumber, string bookingReference, string passengerName, string passportNumber, string flightNumber, string route, string seatNumbers, DateTime departureTime)
        {
            TicketNumber = ticketNumber;
            BookingReference = bookingReference;
            PassengerName = passengerName;
            PassportNumber = passportNumber;
            FlightNumber = flightNumber;
            Route = route;
            SeatNumbers = seatNumbers;
            DepartureTime = departureTime;
            IssueDate = DateTime.Now;
        }

        public string GenerateBoardingPass()
        {
            string deptStr = DepartureTime.ToString("yyyy-MM-dd HH:mm");
            return $@"
+------------------------------------------------------------------+
|                        BOARDING PASS                             |
+------------------------------------------------------------------+
| Ticket No  : {TicketNumber,-35} |
| Booking Ref: {BookingReference,-35} |
| Passenger  : {PassengerName,-35} |
| Passport   : {PassportNumber,-35} |
| Flight     : {FlightNumber,-35} |
| Route      : {Route,-35} |
| Departure  : {deptStr,-35} |
| Seats      : {SeatNumbers,-35} |
+------------------------------------------------------------------+";
        }
    }
}
