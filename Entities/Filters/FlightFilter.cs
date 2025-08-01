using FTS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Entities.Filters
{
    internal class FlightFilter
    {
        public string? DepartureCountry { get; set; }
        public string? DestinationCountry { get; set; }
        public string? DepartureAirport { get; set; }
        public string? ArrivalAirport { get; set; }
        public DateTime? DepartureDate { get; set; }
        public decimal? MaxPrice { get; set; }
        public FlightClass? Class { get; set; }
    }
}
