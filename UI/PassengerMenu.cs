using FTS.Entities;
using FTS.Entities.Filters;
using FTS.Models;
using FTS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.UI
{
    internal class PassengerMenu
    {
        private readonly IFlightService _flightService;
        private readonly IBookingService _bookingService;

        public PassengerMenu(IFlightService flightService, IBookingService bookingService)
        {
            _flightService = flightService;
            _bookingService = bookingService;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\nPassenger Menu:");
                Console.WriteLine("1. View Available Flights");
                Console.WriteLine("2. Book a Flight");
                Console.WriteLine("3. View My Bookings");
                Console.WriteLine("4. Cancel Booking");
                Console.WriteLine("5. Modify Booking");
                Console.WriteLine("6.Filter Flights");
                Console.WriteLine("0. Exit");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewFlights();
                        break;
                    case "2":
                        BookFlight();
                        break;
                    case "3":
                        ViewMyBookings();
                        break;
                    case "4":
                        CancelBooking();
                        break;
                    case "5":
                        ModifyBooking();
                        break;
                    case "6":
                        GetFlightFilterFromUser();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("❌ Invalid choice.");
                        break;
                }
            }
        }

        private void ViewFlights()
        {
            var flights = _flightService.GetAllFlights();
            foreach (var flight in flights)
            {
                Console.WriteLine(flight);
            }
        }

        private void BookFlight()
        {
            int? flightId = InputHelper.GetIntInput("Enter Flight ID");
            var flightClass = InputHelper.GetIntInput("Choose Class (1-Economy, 2-Business, 3-FirstClass)");

            if (flightId.HasValue && flightClass.HasValue)
            {
                var flight = _flightService.GetAllFlights().FirstOrDefault(f => f.Id == flightId.Value);
                if (flight == null)
                {
                    Console.WriteLine(" Flight not found.");
                    return;
                }

                string name = InputHelper.GetStringInput("Enter Passenger Name");
                string email = InputHelper.GetStringInput("Enter Passenger Email");

                var passenger = new Passenger(name, email);
                var booking = new Booking(passenger, (FlightClass)flightClass.Value, flight);
                _bookingService.AddBooking(booking);

                Console.WriteLine($" Booking successful. Passenger ID: {passenger.Id}");
            }
        }


        private void ViewMyBookings()
        {
            int? passengerId = InputHelper.GetIntInput("Enter Passenger ID");
            if (!passengerId.HasValue) return;

            var bookings = _bookingService.GetBookingsByPassengerId(passengerId.Value);
            foreach (var booking in bookings)
            {
                Console.WriteLine(booking);
            }
        }

        private void CancelBooking()
        {
            int? bookingId = InputHelper.GetIntInput("Enter Booking ID to cancel");
            if (!bookingId.HasValue) return;

            if (_bookingService.RemoveBooking(bookingId.Value))
                Console.WriteLine("✅ Booking cancelled.");
            else
                Console.WriteLine("❌ Booking not found.");
        }

        private void ModifyBooking()
        {
            Console.WriteLine("🔧 Booking modification not implemented yet.");
        }
        private void  GetFlightFilterFromUser()
        {
            var filter = new FlightFilter();

            string depCountry = InputHelper.GetStringInput("Enter Departure Country (or press Enter to skip):");
            if (!string.IsNullOrWhiteSpace(depCountry))
                filter.DepartureCountry = depCountry;

            string destCountry = InputHelper.GetStringInput("Enter Destination Country (or press Enter to skip):");
            if (!string.IsNullOrWhiteSpace(destCountry))
                filter.DestinationCountry = destCountry;

            string depAirport = InputHelper.GetStringInput("Enter Departure Airport (or press Enter to skip):");
            if (!string.IsNullOrWhiteSpace(depAirport))
                filter.DepartureAirport = depAirport;

            string arrAirport = InputHelper.GetStringInput("Enter Arrival Airport (or press Enter to skip):");
            if (!string.IsNullOrWhiteSpace(arrAirport))
                filter.ArrivalAirport = arrAirport;

            string dateInput = InputHelper.GetStringInput("Enter Departure Date (yyyy-MM-dd) (or press Enter to skip):");
            if (DateTime.TryParse(dateInput, out DateTime depDate))
                filter.DepartureDate = depDate;

            string priceInput = InputHelper.GetStringInput("Enter Max Price (or press Enter to skip):");
            if (decimal.TryParse(priceInput, out decimal maxPrice))
                filter.MaxPrice = maxPrice;

            Console.WriteLine("Choose Class (1-Economy, 2-Business, 3-First) or press Enter to skip:");
            string classInput = Console.ReadLine();
            if (int.TryParse(classInput, out int classValue) && Enum.IsDefined(typeof(FlightClass), classValue))
                filter.Class = (FlightClass)classValue;
          var flights=  _flightService.FilterFlights(filter);

            foreach (var flight in flights)
            {
                Console.WriteLine(flight);
            }

        }
    }
}
