using FTS.Entities.Filters;
using FTS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Services
{
    internal interface IFlightService
    {
        List<Flight> FilterFlights(FlightFilter filter);
        List<Flight> GetAllFlights();
        public List<(Flight flight, List<string> errors)> ImportValidateAndAddFlights(string importCsvFilePath);

    }
}
