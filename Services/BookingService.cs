using FTS.Entities;
using FTS.Entities.Filters;
using FTS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Services
{
    internal class BookingService : IBookingService
    {
        private static List<Booking> _bookings = new List<Booking>();
        private IFlightService _flightService;

        public List<Booking> GetAllBookings() => _bookings;

        public List<Booking> GetBookingsByPassengerId(int passengerId) =>
            _bookings.Where(b => b.Passenger.Id == passengerId).ToList();

        public BookingService(IFlightService flightService)
        {
            _flightService = flightService;
        }

        public void AddBooking(Booking booking)
        {
          
            bool flightExists = _flightService.GetAllFlights()
                                  .Any(f => f.Id == booking.Flight.Id);

            if (!flightExists)
            {
                throw new InvalidOperationException("Flight does not exist.");
            }

           
            _bookings.Add(booking);
        }

        public bool RemoveBooking(int bookingId)
        {
            var booking = _bookings.FirstOrDefault(b => b.Id == bookingId);
            if (booking != null)
            {
                _bookings.Remove(booking);
                return true;
            }
            return false;
        }

        public bool UpdateBooking(Booking updatedBooking)
        {
            var booking = _bookings.FirstOrDefault(b => b.Id == updatedBooking.Id);
            if (booking != null)
            {
                booking.Flight = updatedBooking.Flight;
                booking.FlightClass = updatedBooking.FlightClass;
                booking.Passenger = updatedBooking.Passenger;
                
                return true;
            }
            return false;
        }

        public List<Booking> FilterBookings(BookingFilter filter)
        {
            var bookings = GetAllBookings().AsEnumerable();

            
            if (filter.Flight != null)
            {
                bookings = bookings.Where(b => b.Flight != null && b.Flight.Id == filter.Flight.Id);
            }

           
            if (!string.IsNullOrWhiteSpace(filter.DepartureCountry))
            {
                bookings = bookings.Where(b => b.Flight != null &&
                                               !string.IsNullOrWhiteSpace(b.Flight.DepartureCountry) &&
                                               b.Flight.DepartureCountry.Equals(filter.DepartureCountry, StringComparison.OrdinalIgnoreCase));
            }

            
            if (!string.IsNullOrWhiteSpace(filter.DestinationCountry))
            {
                bookings = bookings.Where(b => b.Flight != null &&
                                               !string.IsNullOrWhiteSpace(b.Flight.DestinationCountry) &&
                                               b.Flight.DestinationCountry.Equals(filter.DestinationCountry, StringComparison.OrdinalIgnoreCase));
            }

            
            if (!string.IsNullOrWhiteSpace(filter.DepartureAirport))
            {
                bookings = bookings.Where(b => b.Flight != null &&
                                               !string.IsNullOrWhiteSpace(b.Flight.DepartureAirport) &&
                                               b.Flight.DepartureAirport.Equals(filter.DepartureAirport, StringComparison.OrdinalIgnoreCase));
            }

            
            if (!string.IsNullOrWhiteSpace(filter.ArrivalAirport))
            {
                bookings = bookings.Where(b => b.Flight != null &&
                                               !string.IsNullOrWhiteSpace(b.Flight.ArrivalAirport) &&
                                               b.Flight.ArrivalAirport.Equals(filter.ArrivalAirport, StringComparison.OrdinalIgnoreCase));
            }

            
            if (filter.DepartureDate.HasValue)
            {
                bookings = bookings.Where(b => b.Flight != null &&
                                               b.Flight.DepartureDate.Date == filter.DepartureDate.Value.Date);
            }

            
            if (filter.FlightClass.HasValue)
            {
                bookings = bookings.Where(b => b.FlightClass == filter.FlightClass.Value);
            }

            
            if (filter.Price.HasValue)
            {
                bookings = bookings.Where(b => b.Flight != null &&
                                              
                                               filter.FlightClass switch
                                               {
                                                   FlightClass.Economy => b.Flight.EconomyPrice <= filter.Price.Value,
                                                   FlightClass.Business => b.Flight.BusinessPrice <= filter.Price.Value,
                                                   FlightClass.FirstClass => b.Flight.FirstClassPrice <= filter.Price.Value,
                                                   _ => b.Flight.EconomyPrice <= filter.Price.Value ||
                                                        b.Flight.BusinessPrice <= filter.Price.Value ||
                                                        b.Flight.FirstClassPrice <= filter.Price.Value
                                               });
            }

           
            if (!string.IsNullOrWhiteSpace(filter.PassengerName))
            {
                bookings = bookings.Where(b => b.Passenger != null &&
                                               !string.IsNullOrWhiteSpace(b.Passenger.Name) &&
                                               b.Passenger.Name.Contains(filter.PassengerName, StringComparison.OrdinalIgnoreCase));
            }

            return bookings.ToList();
        }

    }

}
