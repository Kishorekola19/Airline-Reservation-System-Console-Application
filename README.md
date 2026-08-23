# Airline Reservation System (.NET C# Console Application)

A feature-rich, object-oriented Console Application built in C# .NET for Visual Studio. This project models a complete Airline Reservation System including flight management, seat reservation, customer registration, employee administration, mock payment processing, and boarding pass generation.

## 🚀 Features

### 👤 Customer Features
- **Account Registration & Authentication**: Register as a new passenger or login with email & password.
- **Flight Search & Discovery**: Search flights by origin, destination, or date.
- **Interactive Seat Mapping**: View real-time seat availability across First Class, Business, and Economy classes.
- **Booking & Ticket Booking**: Select seats, process mock payment (Credit Card, Debit Card, PayPal, Bank Transfer), and generate a confirmed booking with an official boarding pass.
- **Booking Management**: View booking history, view boarding passes, and cancel active bookings to release reserved seats.

### 👨‍✈️ Employee / Staff Features
- **Staff Authentication**: Login as flight staff or operations manager.
- **Flight Management**: Schedule new flights, assign airports, set departure/arrival schedules, base prices, and seat maps.
- **System-Wide Booking Overview**: Monitor customer bookings across all flights.

---

## 🛠 Project Structure

```
AirlineReservationSystem/
│
├── AirlineReservationSystem.sln                 # Visual Studio Solution File
└── AirlineReservationSystem/
    ├── AirlineReservationSystem.csproj          # C# Project File
    ├── Program.cs                               # Main Entry Point & Console UI Flow
    ├── Models/
    │   ├── Airport.cs                           # Airport Model
    │   ├── Airline.cs                           # Airline Model
    │   ├── Flight.cs                            # Flight Schedule & Seat Map
    │   ├── Seat.cs                              # Seat Status & Class Category
    │   ├── User.cs                              # Abstract Base User Class
    │   ├── Customer.cs                          # Customer Profile
    │   ├── Employee.cs                          # Employee Profile
    │   ├── Booking.cs                           # Reservation Record
    │   ├── Ticket.cs                            # Electronic Ticket & Boarding Pass
    │   └── Payment.cs                           # Payment Details
    ├── Services/
    │   ├── DataStore.cs                         # In-Memory Seed Data Context
    │   ├── AuthService.cs                       # User Authentication & Session
    │   ├── FlightService.cs                     # Flight Search & Creation Logic
    │   └── BookingService.cs                    # Seat Booking & Payment Processing
    └── UI/
        └── ConsoleUI.cs                         # Formatted Table & Colorized Console Helpers
```

---

## 💻 How to Open & Run in Visual Studio

1. **Clone the Repository**:
   ```bash
   git clone https://github.com/Kishorekola19/AirlineReservationSystem.git
   cd AirlineReservationSystem
   ```
2. **Open in Visual Studio**:
   - Double-click `AirlineReservationSystem.sln` to open in Visual Studio 2022 or higher.
   - Or open Visual Studio -> `File` -> `Open` -> `Project/Solution...` -> select `AirlineReservationSystem.sln`.
3. **Run the Application**:
   - Press `F5` or `Ctrl + F5` to build and launch the Console application.

---

## 🧪 Pre-configured Seed Credentials for Quick Testing

- **Customer Login**:
  - Email: `alice@example.com`
  - Password: `password`
- **Employee / Staff Login**:
  - Email: `charlie@airline.com`
  - Password: `admin123`
