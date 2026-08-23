namespace AirlineReservationSystem.Models
{
    public abstract class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsLoggedIn { get; set; } = false;

        protected User() { }

        protected User(int userId, string name, string email, string phone, string password = "Password123")
        {
            UserId = userId;
            Name = name;
            Email = email;
            Phone = phone;
            Password = password;
        }

        public virtual bool Login(string password)
        {
            if (Password == password)
            {
                IsLoggedIn = true;
                return true;
            }
            return false;
        }

        public virtual void Logout()
        {
            IsLoggedIn = false;
        }
    }
}
