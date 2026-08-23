namespace AirlineReservationSystem.Models
{
    public class Airport
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public Airport() { }

        public Airport(string code, string name, string city, string country = "USA")
        {
            Code = code;
            Name = name;
            City = city;
            Country = country;
        }

        public override string ToString()
        {
            return $"{Name} ({Code}), {City}";
        }
    }
}
