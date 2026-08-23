using System;
using System.Collections.Generic;
using System.Linq;

namespace AirlineReservationSystem.Models
{
    public class Flight
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public Airport DepartureAirport { get; set; } = null!;
        public Airport ArrivalAirport { get; set; } = null!;
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public decimal BasePrice { get; set; }
        public List<Seat> Seats { get; set; } = new List<Seat>();

        public Flight() { }

        public Flight(int id, string flightNumber, Airport departureAirport, Airport arrivalAirport, DateTime departureTime, DateTime arrivalTime, decimal basePrice = 250.00m)
        {
            Id = id;
            FlightNumber = flightNumber;
            DepartureAirport = departureAirport;
            ArrivalAirport = arrivalAirport;
            DepartureTime = departureTime;
            ArrivalTime = arrivalTime;
            BasePrice = basePrice;
        }

        public void SetSeats(List<Seat> seats)
        {
            Seats = seats ?? new List<Seat>();
        }

        public List<Seat> GetAvailableSeats()
        {
            return Seats.Where(s => !s.IsBooked).ToList();
        }

        public int AvailableSeatCount => Seats.Count(s => !s.IsBooked);

        public TimeSpan Duration => ArrivalTime - DepartureTime;

        public override string ToString()
        {
            return $"{FlightNumber}: {DepartureAirport.Code} -> {ArrivalAirport.Code} | Dept: {DepartureTime:yyyy-MM-dd HH:mm} | Arr: {ArrivalTime:yyyy-MM-dd HH:mm} | Base Price: ${BasePrice:F2} | Available Seats: {AvailableSeatCount}/{Seats.Count}";
        }
    }
}
