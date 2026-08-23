using System;
using System.Collections.Generic;

namespace AirlineReservationSystem.Models
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }

    public class Booking
    {
        public string BookingReference { get; set; } = string.Empty;
        public Customer Customer { get; set; } = null!;
        public Flight Flight { get; set; } = null!;
        public List<Seat> Seats { get; set; } = new List<Seat>();
        public DateTime BookingDate { get; set; } = DateTime.Now;
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public decimal TotalAmount { get; set; }
        public Payment? Payment { get; set; }
        public Ticket? Ticket { get; set; }

        public Booking() { }

        public Booking(string bookingReference, Customer customer, Flight flight, List<Seat> seats, decimal totalAmount)
        {
            BookingReference = bookingReference;
            Customer = customer;
            Flight = flight;
            Seats = seats ?? new List<Seat>();
            TotalAmount = totalAmount;
            BookingDate = DateTime.Now;
            Status = BookingStatus.Pending;
        }

        public void ConfirmBooking(Payment payment, Ticket ticket)
        {
            Payment = payment;
            Ticket = ticket;
            Status = BookingStatus.Confirmed;
            foreach (var seat in Seats)
            {
                seat.IsBooked = true;
            }
        }

        public void CancelBooking()
        {
            Status = BookingStatus.Cancelled;
            foreach (var seat in Seats)
            {
                seat.IsBooked = false;
            }
        }

        public override string ToString()
        {
            string seatList = string.Join(", ", Seats.ConvertAll(s => s.SeatNumber));
            return $"Ref #{BookingReference} | {Customer.Name} | Flight {Flight.FlightNumber} ({Flight.DepartureAirport.Code} -> {Flight.ArrivalAirport.Code}) | Seats: [{seatList}] | Total: ${TotalAmount:F2} | Status: {Status}";
        }
    }
}
