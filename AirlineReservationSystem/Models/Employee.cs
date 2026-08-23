namespace AirlineReservationSystem.Models
{
    public class Employee : User
    {
        public int EmployeeId { get; set; }
        public string Role { get; set; } = "Staff";
        public string Department { get; set; } = "Operations";

        public Employee() { }

        public Employee(int userId, int employeeId, string name, string email, string phone, string role = "Staff", string department = "Operations", string password = "Password123")
            : base(userId, name, email, phone, password)
        {
            EmployeeId = employeeId;
            Role = role;
            Department = department;
        }

        public override string ToString()
        {
            return $"Employee #{EmployeeId}: {Name} ({Role} - {Department})";
        }
    }
}
