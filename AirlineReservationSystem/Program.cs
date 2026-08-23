using System;
using System.Collections.Generic;
using System.Linq;
using AirlineReservationSystem.Models;
using AirlineReservationSystem.Services;
using AirlineReservationSystem.UI;

namespace AirlineReservationSystem
{
    internal class Program
    {
        private static DataStore _dataStore = null!;
        private static AuthService _authService = null!;
        private static FlightService _flightService = null!;
        private static BookingService _bookingService = null!;

        static void Main(string[] args)
        {
            // Initialize Core Application Services
            _dataStore = new DataStore();
            _authService = new AuthService(_dataStore);
            _flightService = new FlightService(_dataStore);
            _bookingService = new BookingService(_dataStore);

            RunMainMenu();
        }

        private static void RunMainMenu()
        {
            while (true)
            {
                ConsoleUI.PrintHeader("Main Menu");
                Console.WriteLine("1. Customer Login");
                Console.WriteLine("2. Register as Customer");
                Console.WriteLine("3. Employee Login");
                Console.WriteLine("4. Register as Employee");
                Console.WriteLine("5. Search & View Flights (Guest Mode)");
                Console.WriteLine("6. Exit Application");
                Console.WriteLine();

                string choice = ConsoleUI.PromptInput("Select an option (1-6)");

                switch (choice)
                {
                    case "1":
                        HandleCustomerLogin();
                        break;
                    case "2":
                        HandleCustomerRegistration();
                        break;
                    case "3":
                        HandleEmployeeLogin();
                        break;
                    case "4":
                        HandleEmployeeRegistration();
                        break;
                    case "5":
                        HandleGuestFlightSearch();
                        break;
                    case "6":
                        ConsoleUI.PrintInfo("Thank you for using Airline Reservation System. Goodbye!");
                        return;
                    default:
                        ConsoleUI.PrintError("Invalid selection! Please enter a number between 1 and 6.");
                        ConsoleUI.WaitForKey();
                        break;
                }
            }
        }

        #region Customer Authentication & Menu

        private static void HandleCustomerLogin()
        {
            ConsoleUI.PrintHeader("Customer Login");
            string email = ConsoleUI.PromptInput("Enter Email");
            string password = ConsoleUI.PromptPassword("Enter Password");

            var customer = _authService.LoginCustomer(email, password);
            if (customer != null)
            {
                ConsoleUI.PrintSuccess($"Welcome back, {customer.Name}!");
                ConsoleUI.WaitForKey();
                RunCustomerMenu(customer);
            }
            else
            {
                ConsoleUI.PrintError("Invalid email or password. Please try again.");
                ConsoleUI.WaitForKey();
            }
        }

        private static void HandleCustomerRegistration()
        {
            ConsoleUI.PrintHeader("Customer Registration");
            string name = ConsoleUI.PromptInput("Enter Full Name");
            string email = ConsoleUI.PromptInput("Enter Email Address");
            string phone = ConsoleUI.PromptInput("Enter Phone Number");
            string passport = ConsoleUI.PromptInput("Enter Passport Number");
            string password = ConsoleUI.PromptPassword("Create Password");

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(passport))
            {
                ConsoleUI.PrintError("Name, Email, and Passport Number are required!");
                ConsoleUI.WaitForKey();
                return;
            }

            var customer = _authService.RegisterCustomer(name, email, phone, passport, password);
            ConsoleUI.PrintSuccess($"Account created successfully! Your Customer ID is #{customer.UserId}.");
            ConsoleUI.WaitForKey();
        }

        private static void RunCustomerMenu(Customer customer)
        {
            while (true)
            {
                ConsoleUI.PrintHeader($"Customer Portal ({customer.Name})");
                Console.WriteLine("1. Search & View Flights");
                Console.WriteLine("2. Book a Flight");
                Console.WriteLine("3. View My Bookings");
                Console.WriteLine("4. Cancel a Booking");
                Console.WriteLine("5. Print Boarding Pass");
                Console.WriteLine("6. Logout");
                Console.WriteLine();

                string choice = ConsoleUI.PromptInput("Select an option (1-6)");

                switch (choice)
                {
                    case "1":
                        HandleSearchFlights();
                        break;
                    case "2":
                        HandleBookFlight(customer);
                        break;
                    case "3":
                        HandleViewCustomerBookings(customer);
                        break;
                    case "4":
                        HandleCancelBooking(customer);
                        break;
                    case "5":
                        HandlePrintBoardingPass(customer);
                        break;
                    case "6":
                        _authService.Logout();
                        ConsoleUI.PrintInfo("Logged out successfully.");
                        ConsoleUI.WaitForKey();
                        return;
                    default:
                        ConsoleUI.PrintError("Invalid choice.");
                        ConsoleUI.WaitForKey();
                        break;
                }
            }
        }

        #endregion

        #region Employee Authentication & Menu

        private static void HandleEmployeeLogin()
        {
            ConsoleUI.PrintHeader("Employee Login");
            string email = ConsoleUI.PromptInput("Enter Staff Email");
            string password = ConsoleUI.PromptPassword("Enter Password");

            var employee = _authService.LoginEmployee(email, password);
            if (employee != null)
            {
                ConsoleUI.PrintSuccess($"Welcome, {employee.Name} ({employee.Role} - {employee.Department})!");
                ConsoleUI.WaitForKey();
                RunEmployeeMenu(employee);
            }
            else
            {
                ConsoleUI.PrintError("Invalid employee credentials!");
                ConsoleUI.WaitForKey();
            }
        }

        private static void HandleEmployeeRegistration()
        {
            ConsoleUI.PrintHeader("Employee Registration");
            string name = ConsoleUI.PromptInput("Enter Full Name");
            string email = ConsoleUI.PromptInput("Enter Staff Email");
            string phone = ConsoleUI.PromptInput("Enter Phone Number");
            string role = ConsoleUI.PromptInput("Enter Staff Role (e.g. Agent, Manager)");
            string dept = ConsoleUI.PromptInput("Enter Department (e.g. Operations, Support)");
            string password = ConsoleUI.PromptPassword("Create Password");

            var employee = _authService.RegisterEmployee(name, email, phone, role, dept, password);
            ConsoleUI.PrintSuccess($"Employee account registered! Employee ID is #{employee.EmployeeId}.");
            ConsoleUI.WaitForKey();
        }

        private static void RunEmployeeMenu(Employee employee)
        {
            while (true)
            {
                ConsoleUI.PrintHeader($"Employee Portal ({employee.Name} - {employee.Role})");
                Console.WriteLine("1. View All Flights");
                Console.WriteLine("2. Add New Flight");
                Console.WriteLine("3. View All Customer Bookings");
                Console.WriteLine("4. Logout");
                Console.WriteLine();

                string choice = ConsoleUI.PromptInput("Select an option (1-4)");

                switch (choice)
                {
                    case "1":
                        ConsoleUI.PrintHeader("All Scheduled Flights");
                        ConsoleUI.DisplayFlightList(_flightService.GetAllFlights());
                        ConsoleUI.WaitForKey();
                        break;
                    case "2":
                        HandleAddNewFlight();
                        break;
                    case "3":
                        HandleViewAllBookings();
                        break;
                    case "4":
                        _authService.Logout();
                        ConsoleUI.PrintInfo("Employee logged out.");
                        ConsoleUI.WaitForKey();
                        return;
                    default:
                        ConsoleUI.PrintError("Invalid choice.");
                        ConsoleUI.WaitForKey();
                        break;
                }
            }
        }

        private static void HandleAddNewFlight()
        {
            ConsoleUI.PrintHeader("Add New Scheduled Flight");

            if (_dataStore.Airlines.Count == 0)
            {
                ConsoleUI.PrintError("No airlines available.");
                ConsoleUI.WaitForKey();
                return;
            }

            Console.WriteLine("Available Airlines:");
            for (int i = 0; i < _dataStore.Airlines.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_dataStore.Airlines[i].Name} ({_dataStore.Airlines[i].Code})");
            }
            string airlineChoiceStr = ConsoleUI.PromptInput("Select Airline (1-" + _dataStore.Airlines.Count + ")");
            if (!int.TryParse(airlineChoiceStr, out int airlineIdx) || airlineIdx < 1 || airlineIdx > _dataStore.Airlines.Count)
            {
                ConsoleUI.PrintError("Invalid airline choice.");
                ConsoleUI.WaitForKey();
                return;
            }
            var selectedAirline = _dataStore.Airlines[airlineIdx - 1];

            string flightNum = ConsoleUI.PromptInput("Enter Flight Number (e.g. DL505)");
            string origin = ConsoleUI.PromptInput("Enter Departure Airport Code (e.g. JFK, LHR)");
            string dest = ConsoleUI.PromptInput("Enter Destination Airport Code (e.g. DXB, SFO)");
            string deptTimeStr = ConsoleUI.PromptInput("Enter Departure Date/Time (yyyy-MM-dd HH:mm)");
            string arrTimeStr = ConsoleUI.PromptInput("Enter Arrival Date/Time (yyyy-MM-dd HH:mm)");
            string priceStr = ConsoleUI.PromptInput("Enter Base Ticket Price ($)");

            if (!DateTime.TryParse(deptTimeStr, out DateTime deptTime) ||
                !DateTime.TryParse(arrTimeStr, out DateTime arrTime) ||
                !decimal.TryParse(priceStr, out decimal basePrice))
            {
                ConsoleUI.PrintError("Invalid date/time or price format!");
                ConsoleUI.WaitForKey();
                return;
            }

            var flight = _flightService.AddFlight(flightNum, origin.ToUpper(), dest.ToUpper(), deptTime, arrTime, basePrice, selectedAirline);
            ConsoleUI.PrintSuccess($"Flight {flight.FlightNumber} added successfully to {selectedAirline.Name}!");
            ConsoleUI.WaitForKey();
        }

        private static void HandleViewAllBookings()
        {
            ConsoleUI.PrintHeader("All Customer Bookings System-Wide");
            var bookings = _bookingService.GetAllBookings();

            if (bookings.Count == 0)
            {
                ConsoleUI.PrintInfo("No bookings found in the system.");
            }
            else
            {
                foreach (var b in bookings)
                {
                    Console.WriteLine(b.ToString());
                }
            }
            ConsoleUI.WaitForKey();
        }

        #endregion

        #region Flight Search & Booking Logic

        private static void HandleGuestFlightSearch()
        {
            ConsoleUI.PrintHeader("Flight Search (Guest Mode)");
            HandleSearchFlights();
        }

        private static void HandleSearchFlights()
        {
            ConsoleUI.PrintSubHeader("Flight Search");
            string origin = ConsoleUI.PromptInput("Enter Origin City or Airport Code (Press Enter for any)");
            string dest = ConsoleUI.PromptInput("Enter Destination City or Airport Code (Press Enter for any)");

            var flights = _flightService.SearchFlights(origin, dest);
            Console.WriteLine();
            ConsoleUI.DisplayFlightList(flights);
            ConsoleUI.WaitForKey();
        }

        private static void HandleBookFlight(Customer customer)
        {
            ConsoleUI.PrintHeader("Book a Flight");
            var flights = _flightService.GetAllFlights();
            ConsoleUI.DisplayFlightList(flights);

            string flightNum = ConsoleUI.PromptInput("Enter Flight Number to Book (e.g. DL101)");
            var flight = _flightService.GetFlightByNumber(flightNum);

            if (flight == null)
            {
                ConsoleUI.PrintError("Flight not found!");
                ConsoleUI.WaitForKey();
                return;
            }

            ConsoleUI.DisplaySeatMap(flight);

            string seatInput = ConsoleUI.PromptInput("Enter Seat Numbers to Book (comma separated, e.g. 1A, 1B)");
            var seatNums = seatInput.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();

            if (seatNums.Count == 0)
            {
                ConsoleUI.PrintError("No seats specified!");
                ConsoleUI.WaitForKey();
                return;
            }

            Console.WriteLine("\nPayment Method Options:");
            Console.WriteLine("1. Credit Card");
            Console.WriteLine("2. Debit Card");
            Console.WriteLine("3. PayPal");
            Console.WriteLine("4. Bank Transfer");
            string payChoice = ConsoleUI.PromptInput("Select Payment Method (1-4)");

            PaymentMethod method = payChoice switch
            {
                "2" => PaymentMethod.DebitCard,
                "3" => PaymentMethod.PayPal,
                "4" => PaymentMethod.BankTransfer,
                _ => PaymentMethod.CreditCard
            };

            var booking = _bookingService.CreateBooking(customer, flight, seatNums, method);

            if (booking != null && booking.Ticket != null)
            {
                ConsoleUI.PrintSuccess("Booking Confirmed!");
                Console.WriteLine($"Booking Reference: {booking.BookingReference}");
                Console.WriteLine($"Total Paid: ${booking.TotalAmount:F2}");
                Console.WriteLine(booking.Ticket.GenerateBoardingPass());
            }
            else
            {
                ConsoleUI.PrintError("Booking failed! Selected seats may already be booked or invalid.");
            }
            ConsoleUI.WaitForKey();
        }

        private static void HandleViewCustomerBookings(Customer customer)
        {
            ConsoleUI.PrintHeader("My Bookings");
            var bookings = _bookingService.GetCustomerBookings(customer);

            if (bookings.Count == 0)
            {
                ConsoleUI.PrintInfo("You currently have no active or historical bookings.");
            }
            else
            {
                foreach (var b in bookings)
                {
                    Console.WriteLine(b.ToString());
                }
            }
            ConsoleUI.WaitForKey();
        }

        private static void HandleCancelBooking(Customer customer)
        {
            ConsoleUI.PrintHeader("Cancel Booking");
            var bookings = _bookingService.GetCustomerBookings(customer);

            if (bookings.Count == 0)
            {
                ConsoleUI.PrintInfo("You have no bookings to cancel.");
                ConsoleUI.WaitForKey();
                return;
            }

            foreach (var b in bookings)
            {
                Console.WriteLine(b.ToString());
            }

            string refCode = ConsoleUI.PromptInput("Enter Booking Reference Code to Cancel");
            if (_bookingService.CancelBooking(refCode))
            {
                ConsoleUI.PrintSuccess($"Booking #{refCode} has been cancelled and seats released.");
            }
            else
            {
                ConsoleUI.PrintError("Could not cancel booking. Invalid reference code or already cancelled.");
            }
            ConsoleUI.WaitForKey();
        }

        private static void HandlePrintBoardingPass(Customer customer)
        {
            ConsoleUI.PrintHeader("Print Boarding Pass");
            var bookings = _bookingService.GetCustomerBookings(customer);

            if (bookings.Count == 0)
            {
                ConsoleUI.PrintInfo("You have no confirmed bookings.");
                ConsoleUI.WaitForKey();
                return;
            }

            string refCode = ConsoleUI.PromptInput("Enter Booking Reference Code");
            var booking = bookings.FirstOrDefault(b => b.BookingReference.Equals(refCode, StringComparison.OrdinalIgnoreCase));

            if (booking != null && booking.Ticket != null && booking.Status == BookingStatus.Confirmed)
            {
                Console.WriteLine(booking.Ticket.GenerateBoardingPass());
            }
            else
            {
                ConsoleUI.PrintError("Boarding pass unavailable for this booking reference.");
            }
            ConsoleUI.WaitForKey();
        }

        #endregion
    }
}
