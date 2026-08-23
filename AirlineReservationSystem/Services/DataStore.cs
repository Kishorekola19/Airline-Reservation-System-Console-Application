using System;
using System.Collections.Generic;
using AirlineReservationSystem.Models;

namespace AirlineReservationSystem.Services
{
    public class DataStore
    {
        public List<Airport> Airports { get; set; } = new List<Airport>();
        public List<Airline> Airlines { get; set; } = new List<Airline>();
        public List<Flight> Flights { get; set; } = new List<Flight>();
        public List<Customer> Customers { get; set; } = new List<Customer>();
        public List<Employee> Employees { get; set; } = new List<Employee>();
        public List<Booking> Bookings { get; set; } = new List<Booking>();

        public DataStore()
        {
            SeedInitialData();
        }

        private void SeedInitialData()
        {
            // Seed Airports
            var jfk = new Airport("JFK", "John F. Kennedy International Airport", "New York", "USA");
            var lhr = new Airport("LHR", "London Heathrow Airport", "London", "UK");
            var dxb = new Airport("DXB", "Dubai International Airport", "Dubai", "UAE");
            var sfo = new Airport("SFO", "San Francisco International Airport", "San Francisco", "USA");
            var hnd = new Airport("HND", "Tokyo Haneda Airport", "Tokyo", "Japan");

            Airports.AddRange(new[] { jfk, lhr, dxb, sfo, hnd });

            // Seed Airlines
            var delta = new Airline(1, "Delta Air Lines", "DL");
            var ba = new Airline(2, "British Airways", "BA");
            var emirates = new Airline(3, "Emirates", "EK");

            Airlines.AddRange(new[] { delta, ba, emirates });

            // Seed Flights & Seats
            var f1 = new Flight(101, "DL101", jfk, lhr, DateTime.Now.AddDays(2).AddHours(4), DateTime.Now.AddDays(2).AddHours(12), 450.00m);
            f1.SetSeats(GenerateSeats());

            var f2 = new Flight(102, "BA202", lhr, dxb, DateTime.Now.AddDays(3).AddHours(6), DateTime.Now.AddDays(3).AddHours(14), 550.00m);
            f2.SetSeats(GenerateSeats());

            var f3 = new Flight(103, "EK303", dxb, sfo, DateTime.Now.AddDays(4).AddHours(2), DateTime.Now.AddDays(4).AddHours(18), 850.00m);
            f3.SetSeats(GenerateSeats());

            var f4 = new Flight(104, "DL404", sfo, hnd, DateTime.Now.AddDays(5).AddHours(8), DateTime.Now.AddDays(5).AddHours(19), 700.00m);
            f4.SetSeats(GenerateSeats());

            Flights.AddRange(new[] { f1, f2, f3, f4 });

            delta.AddFlight(f1);
            delta.AddFlight(f4);
            ba.AddFlight(f2);
            emirates.AddFlight(f3);

            // Seed Initial Users
            var c1 = new Customer(1, "Alice Smith", "alice@example.com", "555-0101", "A1234567", "password");
            var c2 = new Customer(2, "Bob Johnson", "bob@example.com", "555-0102", "B9876543", "password");
            Customers.AddRange(new[] { c1, c2 });

            var e1 = new Employee(1, 1001, "Charlie Admin", "charlie@airline.com", "555-0201", "Manager", "Operations", "admin123");
            var e2 = new Employee(2, 1002, "Diana Staff", "diana@airline.com", "555-0202", "Agent", "Customer Care", "staff123");
            Employees.AddRange(new[] { e1, e2 });
        }

        private List<Seat> GenerateSeats()
        {
            var seats = new List<Seat>();
            string[] rows = { "1", "2", "3", "4", "5", "6" };
            char[] cols = { 'A', 'B', 'C', 'D' };

            foreach (var row in rows)
            {
                foreach (var col in cols)
                {
                    string seatNum = $"{row}{col}";
                    SeatClass category = (row == "1") ? SeatClass.FirstClass :
                                         (row == "2" || row == "3") ? SeatClass.Business : SeatClass.Economy;
                    decimal multiplier = category switch
                    {
                        SeatClass.FirstClass => 2.5m,
                        SeatClass.Business => 1.8m,
                        SeatClass.PremiumEconomy => 1.3m,
                        _ => 1.0m
                    };
                    seats.Add(new Seat(seatNum, category, multiplier));
                }
            }
            return seats;
        }
    }
}
