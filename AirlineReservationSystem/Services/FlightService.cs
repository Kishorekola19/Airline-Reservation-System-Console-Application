using System;
using System.Collections.Generic;
using System.Linq;
using AirlineReservationSystem.Models;

namespace AirlineReservationSystem.Services
{
    public class FlightService
    {
        private readonly DataStore _dataStore;

        public FlightService(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<Flight> GetAllFlights()
        {
            return _dataStore.Flights;
        }

        public Flight? GetFlightByNumber(string flightNumber)
        {
            return _dataStore.Flights.FirstOrDefault(f => f.FlightNumber.Equals(flightNumber, StringComparison.OrdinalIgnoreCase));
        }

        public List<Flight> SearchFlights(string? origin, string? destination, DateTime? date = null)
        {
            var query = _dataStore.Flights.AsQueryable();

            if (!string.IsNullOrWhiteSpace(origin))
            {
                query = query.Where(f => f.DepartureAirport.Code.Equals(origin, StringComparison.OrdinalIgnoreCase) ||
                                         f.DepartureAirport.City.Contains(origin, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(destination))
            {
                query = query.Where(f => f.ArrivalAirport.Code.Equals(destination, StringComparison.OrdinalIgnoreCase) ||
                                         f.ArrivalAirport.City.Contains(destination, StringComparison.OrdinalIgnoreCase));
            }

            if (date.HasValue)
            {
                query = query.Where(f => f.DepartureTime.Date == date.Value.Date);
            }

            return query.ToList();
        }

        public Flight AddFlight(string flightNumber, string originCode, string destCode, DateTime departureTime, DateTime arrivalTime, decimal basePrice, Airline airline)
        {
            var origin = _dataStore.Airports.FirstOrDefault(a => a.Code.Equals(originCode, StringComparison.OrdinalIgnoreCase))
                         ?? new Airport(originCode, originCode, originCode);

            var dest = _dataStore.Airports.FirstOrDefault(a => a.Code.Equals(destCode, StringComparison.OrdinalIgnoreCase))
                       ?? new Airport(destCode, destCode, destCode);

            int nextId = _dataStore.Flights.Count > 0 ? _dataStore.Flights.Max(f => f.Id) + 1 : 101;
            var flight = new Flight(nextId, flightNumber, origin, dest, departureTime, arrivalTime, basePrice);

            // Default seat layout
            var seats = new List<Seat>();
            string[] rows = { "1", "2", "3", "4" };
            char[] cols = { 'A', 'B', 'C', 'D' };
            foreach (var r in rows)
            {
                foreach (var c in cols)
                {
                    SeatClass cls = (r == "1") ? SeatClass.Business : SeatClass.Economy;
                    decimal mult = (r == "1") ? 1.8m : 1.0m;
                    seats.Add(new Seat($"{r}{c}", cls, mult));
                }
            }
            flight.SetSeats(seats);

            _dataStore.Flights.Add(flight);
            airline.AddFlight(flight);

            return flight;
        }
    }
}
