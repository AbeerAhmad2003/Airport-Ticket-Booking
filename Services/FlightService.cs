using FTS.Entities.Filters;
using FTS.Models;
using FTS.Repositories;
using FTS.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Services
{
    internal class FlightService:IFlightService
    {
        private readonly IFlightRepository _flightRepository;

        public FlightService(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }
        public List<Flight> GetAllFlights()
        {
            return _flightRepository.GetAllFlights();
        }

        public List<Flight> FilterFlights(FlightFilter filter)
        {
            var flights = _flightRepository.GetAllFlights().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(filter.DepartureCountry))
                flights = flights.Where(f => f.DepartureCountry.Equals(filter.DepartureCountry, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filter.DestinationCountry))
                flights = flights.Where(f => f.DestinationCountry.Equals(filter.DestinationCountry, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filter.DepartureAirport))
                flights = flights.Where(f => f.DepartureAirport.Equals(filter.DepartureAirport, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filter.ArrivalAirport))
                flights = flights.Where(f => f.ArrivalAirport.Equals(filter.ArrivalAirport, StringComparison.OrdinalIgnoreCase));

            if (filter.DepartureDate.HasValue)
                flights = flights.Where(f => f.DepartureDate.Date == filter.DepartureDate.Value.Date);

            if (filter.Class.HasValue && filter.MaxPrice.HasValue)
            {
                switch (filter.Class.Value)
                {
                    case FlightClass.Economy:
                        flights = flights.Where(f => f.EconomyPrice <= filter.MaxPrice.Value);
                        break;
                    case FlightClass.Business:
                        flights = flights.Where(f => f.BusinessPrice <= filter.MaxPrice.Value);
                        break;
                    case FlightClass.FirstClass:
                        flights = flights.Where(f => f.FirstClassPrice <= filter.MaxPrice.Value);
                        break;
                }
            }
            else if (!filter.Class.HasValue && filter.MaxPrice.HasValue)
            {
                flights = flights.Where(f =>
                    f.EconomyPrice <= filter.MaxPrice.Value ||
                    f.BusinessPrice <= filter.MaxPrice.Value ||
                    f.FirstClassPrice <= filter.MaxPrice.Value);
            }

            return flights.ToList();
        }

        public List<(Flight flight, List<string> errors)> ImportValidateAndAddFlights(string importCsvFilePath)
        {
            var results = new List<(Flight, List<string>)>();
            var existingIds = _flightRepository.GetAllFlights().Select(f => f.Id).ToHashSet();
            var importedFlights = _flightRepository.ImportFlightsFromFile(importCsvFilePath);

           
            var validFlights = new List<Flight>();

            foreach (var flight in importedFlights)
            {
                var errors = FlightValidator.Validate(flight,existingIds);
                results.Add((flight, errors));

              
                if (errors.Count == 0)
                {
                    validFlights.Add(flight);
                }
            }

           
            if (validFlights.Any())
            {
                _flightRepository.AppendFlightsToFile(validFlights);
            }

            return results;
        }


    }
}
