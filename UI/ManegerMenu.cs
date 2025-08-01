using FTS.Entities.Filters;
using FTS.Models;
using FTS.Services;
using FTS.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.UI
{
    internal class ManagerMenu
    {
        private readonly IBookingService _bookingService;
        private readonly IFlightService _flightService;

        public ManagerMenu(IBookingService bookingService, IFlightService flightService)
        {
            _bookingService = bookingService;
            _flightService = flightService;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\n--- Manager Menu ---");
                Console.WriteLine("1. Filter Bookings");
                Console.WriteLine("2. Batch Flight Upload & Validate");
                Console.WriteLine("3. Show Flight Model Validation Details");
                Console.WriteLine("0. Exit");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        FilterBookingsMenu();
                        break;
                    case "2":
                        BatchUploadAndValidateFlights();
                        break;
                    case "3":
                        ShowFlightModelValidationDetails();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }

        private void FilterBookingsMenu()
        {
            var filter = new BookingFilter();

            Console.WriteLine("Filter by Flight ID? (y/n)");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                Console.Write("Enter Flight ID: ");
                if (int.TryParse(Console.ReadLine(), out int flightId))
                    filter.Flight = new Flight { Id = flightId };
            }

            Console.WriteLine("Filter by Price? (y/n)");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                Console.Write("Enter max price: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal price))
                    filter.Price = price;
            }

            Console.WriteLine("Filter by Departure Country? (y/n)");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                Console.Write("Enter departure country: ");
                filter.DepartureCountry = Console.ReadLine();
            }

            Console.WriteLine("Filter by Destination Country? (y/n)");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                Console.Write("Enter destination country: ");
                filter.DestinationCountry = Console.ReadLine();
            }

            Console.WriteLine("Filter by Departure Airport? (y/n)");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                Console.Write("Enter departure airport: ");
                filter.DepartureAirport = Console.ReadLine();
            }

            Console.WriteLine("Filter by Arrival Airport? (y/n)");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                Console.Write("Enter arrival airport: ");
                filter.ArrivalAirport = Console.ReadLine();
            }

            Console.WriteLine("Filter by Departure Date? (y/n)");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                Console.Write("Enter departure date (MM-DD-YYYY): ");
                if (DateTime.TryParse(Console.ReadLine(), out DateTime depDate))
                    filter.DepartureDate = depDate;
            }

            Console.WriteLine("Filter by Passenger Name? (y/n)");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                Console.Write("Enter passenger name (partial or full): ");
                filter.PassengerName = Console.ReadLine();
            }

            Console.WriteLine("Filter by Flight Class? (y/n)");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                Console.WriteLine("Choose class: (1) Economy, (2) Business, (3) First Class");
                if (int.TryParse(Console.ReadLine(), out int classChoice))
                {
                    filter.FlightClass = classChoice switch
                    {
                        1 => FlightClass.Economy,
                        2 => FlightClass.Business,
                        3 => FlightClass.FirstClass,
                        _ => null
                    };
                }
            }

           
            var filteredBookings = _bookingService.FilterBookings(filter);

            Console.WriteLine($"\nFound {filteredBookings.Count} booking(s) matching filter criteria:");

            foreach (var booking in filteredBookings)
            {
                Console.WriteLine(booking);
            }
        }


        private void BatchUploadAndValidateFlights()
        {
            Console.Write("Enter path to CSV file: ");
            var path = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Invalid file path.");
                return;
            }

            var results = _flightService.ImportValidateAndAddFlights(path);

            foreach (var (flight, errors) in results)
            {
                if (errors.Count > 0)
                {
                    Console.WriteLine($"Flight ID {flight.Id} has the following errors:");
                    foreach (var error in errors)
                    {
                        Console.WriteLine($" - {error}");
                    }
                }
                else
                {
                    Console.WriteLine($"Flight ID {flight.Id} added successfully.");
                }
            }
        }

        private void ShowFlightModelValidationDetails()
        {
            Console.WriteLine("\n--- Flight Model Validation Details (Dynamic) ---");
            var validationDetails = ValidationMetadataProvider.GetValidationMetadata<Flight>();

            foreach (var prop in validationDetails)
            {
                Console.WriteLine($"{prop.Key}:");
                foreach (var detail in prop.Value)
                {
                    Console.WriteLine($"  - {detail.Key}: {detail.Value}");
                }
            }
        }
    }

}
