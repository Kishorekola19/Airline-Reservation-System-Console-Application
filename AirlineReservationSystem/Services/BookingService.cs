using System;
using System.Collections.Generic;
using System.Linq;
using AirlineReservationSystem.Models;

namespace AirlineReservationSystem.Services
{
    public class BookingService
    {
        private readonly DataStore _dataStore;

        public BookingService(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public Booking? CreateBooking(Customer customer, Flight flight, List<string> selectedSeatNumbers, PaymentMethod paymentMethod)
        {
            if (customer == null || flight == null || selectedSeatNumbers == null || selectedSeatNumbers.Count == 0)
                return null;

            var chosenSeats = new List<Seat>();
            foreach (var seatNum in selectedSeatNumbers)
            {
                var seat = flight.Seats.FirstOrDefault(s => s.SeatNumber.Equals(seatNum, StringComparison.OrdinalIgnoreCase));
                if (seat == null || seat.IsBooked)
                {
                    // Seat unavailable or invalid
                    return null;
                }
                chosenSeats.Add(seat);
            }

            // Calculate total price
            decimal totalAmount = chosenSeats.Sum(s => flight.BasePrice * s.PriceMultiplier);

            // Generate Booking Reference
            string bookingRef = "BK-" + Guid.NewGuid().ToString("N")[..8].ToUpper();

            var booking = new Booking(bookingRef, customer, flight, chosenSeats, totalAmount);

            // Process Payment
            string paymentId = "PAY-" + Guid.NewGuid().ToString("N")[..8].ToUpper();
            var payment = new Payment(paymentId, bookingRef, totalAmount, paymentMethod);

            // Generate Ticket
            string ticketId = "TKT-" + Guid.NewGuid().ToString("N")[..10].ToUpper();
            string seatListStr = string.Join(", ", chosenSeats.Select(s => s.SeatNumber));
            string routeStr = $"{flight.DepartureAirport.Code} -> {flight.ArrivalAirport.Code}";
            var ticket = new Ticket(ticketId, bookingRef, customer.Name, customer.PassportNumber, flight.FlightNumber, routeStr, seatListStr, flight.DepartureTime);

            // Confirm Booking
            booking.ConfirmBooking(payment, ticket);

            _dataStore.Bookings.Add(booking);
            customer.Bookings.Add(booking);

            return booking;
        }

        public List<Booking> GetCustomerBookings(Customer customer)
        {
            return _dataStore.Bookings.Where(b => b.Customer.UserId == customer.UserId).ToList();
        }

        public List<Booking> GetAllBookings()
        {
            return _dataStore.Bookings;
        }

        public bool CancelBooking(string bookingReference)
        {
            var booking = _dataStore.Bookings.FirstOrDefault(b => b.BookingReference.Equals(bookingReference, StringComparison.OrdinalIgnoreCase));
            if (booking != null && booking.Status != BookingStatus.Cancelled)
            {
                booking.CancelBooking();
                return true;
            }
            return false;
        }
    }
}
