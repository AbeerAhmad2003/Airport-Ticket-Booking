using FTS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Validation
{
    public static class FlightValidator
    {
        public static List<string> Validate(Flight flight, IEnumerable<int>? existingIds = null)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(flight.DepartureCountry))
                errors.Add("Departure country is required.");

            if (string.IsNullOrWhiteSpace(flight.DestinationCountry))
                errors.Add("Destination country is required.");

            if (flight.DepartureDate.Date < DateTime.Today)
                errors.Add("Departure date must be today or later.");

            if (string.IsNullOrWhiteSpace(flight.DepartureAirport))
                errors.Add("Departure airport is required.");

            if (string.IsNullOrWhiteSpace(flight.ArrivalAirport))
                errors.Add("Arrival airport is required.");

            if (flight.BasePrice <= 0)
                errors.Add("Base price must be positive.");
            if (existingIds != null && existingIds.Contains(flight.Id))
                errors.Add($"Flight ID {flight.Id} is duplicated.");

            return errors;
        }
    }
}
