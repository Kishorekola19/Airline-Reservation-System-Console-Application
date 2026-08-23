using System.Collections.Generic;

namespace AirlineReservationSystem.Models
{
    public class Airline
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public List<Flight> Flights { get; set; } = new List<Flight>();

        public Airline() { }

        public Airline(int id, string name, string code)
        {
            Id = id;
            Name = name;
            Code = code;
        }

        public void AddFlight(Flight flight)
        {
            if (flight != null && !Flights.Contains(flight))
            {
                Flights.Add(flight);
            }
        }

        public override string ToString()
        {
            return $"{Name} [{Code}]";
        }
    }
}
