using System;
using System.Linq;
using AirlineReservationSystem.Models;

namespace AirlineReservationSystem.Services
{
    public class AuthService
    {
        private readonly DataStore _dataStore;

        public User? CurrentUser { get; private set; }

        public AuthService(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public Customer? LoginCustomer(string email, string password)
        {
            var customer = _dataStore.Customers.FirstOrDefault(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (customer != null && customer.Login(password))
            {
                CurrentUser = customer;
                return customer;
            }
            return null;
        }

        public Customer RegisterCustomer(string name, string email, string phone, string passportNumber, string password)
        {
            int nextId = _dataStore.Customers.Count > 0 ? _dataStore.Customers.Max(c => c.UserId) + 1 : 1;
            var customer = new Customer(nextId, name, email, phone, passportNumber, password);
            _dataStore.Customers.Add(customer);
            return customer;
        }

        public Employee? LoginEmployee(string email, string password)
        {
            var employee = _dataStore.Employees.FirstOrDefault(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (employee != null && employee.Login(password))
            {
                CurrentUser = employee;
                return employee;
            }
            return null;
        }

        public Employee RegisterEmployee(string name, string email, string phone, string role, string department, string password)
        {
            int nextUserId = _dataStore.Employees.Count > 0 ? _dataStore.Employees.Max(e => e.UserId) + 1 : 1;
            int nextEmpId = _dataStore.Employees.Count > 0 ? _dataStore.Employees.Max(e => e.EmployeeId) + 1 : 1001;
            var employee = new Employee(nextUserId, nextEmpId, name, email, phone, role, department, password);
            _dataStore.Employees.Add(employee);
            return employee;
        }

        public void Logout()
        {
            if (CurrentUser != null)
            {
                CurrentUser.Logout();
                CurrentUser = null;
            }
        }
    }
}
