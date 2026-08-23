using System;
using System.Collections.Generic;
using AirlineReservationSystem.Models;

namespace AirlineReservationSystem.UI
{
    public static class ConsoleUI
    {
        public static void PrintHeader(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================================================");
            Console.WriteLine($"   AIRLINE RESERVATION SYSTEM - {title.ToUpper()}");
            Console.WriteLine("==================================================================================");
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void PrintSubHeader(string subtitle)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"--- {subtitle} ---");
            Console.ResetColor();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[SUCCESS] {message}");
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {message}");
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"[INFO] {message}");
            Console.ResetColor();
        }

        public static string PromptInput(string label)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{label}: ");
            Console.ResetColor();
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }

        public static string PromptPassword(string label = "Enter Password")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{label}: ");
            Console.ResetColor();

            string pass = string.Empty;
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (pass.Length > 0)
                    {
                        pass = pass[..^1];
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    pass += key.KeyChar;
                    Console.Write("*");
                }
            }
            return pass;
        }

        public static void DisplayFlightList(List<Flight> flights)
        {
            if (flights == null || flights.Count == 0)
            {
                PrintError("No flights found.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("{0,-8} | {1,-6} | {2,-15} | {3,-15} | {4,-16} | {5,-8} | {6,-10}",
                "Flight", "Code", "Origin", "Destination", "Departure", "Base Price", "Seats Available");
            Console.WriteLine(new string('-', 92));
            Console.ResetColor();

            foreach (var f in flights)
            {
                Console.WriteLine("{0,-8} | {1,-6} | {2,-15} | {3,-15} | {4,-16:yyyy-MM-dd HH:mm} | ${5,-9:F2} | {6}/{7}",
                    f.Id,
                    f.FlightNumber,
                    $"{f.DepartureAirport.City} ({f.DepartureAirport.Code})",
                    $"{f.ArrivalAirport.City} ({f.ArrivalAirport.Code})",
                    f.DepartureTime,
                    f.BasePrice,
                    f.AvailableSeatCount,
                    f.Seats.Count);
            }
            Console.WriteLine();
        }

        public static void DisplaySeatMap(Flight flight)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n--- Seat Map for Flight {flight.FlightNumber} ---");
            Console.ResetColor();

            Console.WriteLine("Available Seats ( [X] = Booked, [Seat#] = Available ):");
            Console.WriteLine();

            int colCount = 0;
            foreach (var seat in flight.Seats)
            {
                if (seat.IsBooked)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write($" [{seat.SeatNumber}: X] ");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($" [{seat.SeatNumber}: ${flight.BasePrice * seat.PriceMultiplier:F0}] ");
                }
                Console.ResetColor();

                colCount++;
                if (colCount % 4 == 0)
                {
                    Console.WriteLine();
                }
            }
            Console.WriteLine();
        }

        public static void WaitForKey()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(intercept: true);
        }
    }
}
