using CsvHelper.Configuration;
using FTS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS
{
    public class FlightMap : ClassMap<Flight>
    {
        
        
            public FlightMap()
        {
            Map(f => f.Id).Name("Id");
            Map(f => f.DepartureCountry).Name("DepartureCountry");
            Map(f => f.DestinationCountry).Name("DestinationCountry");
            Map(f => f.DepartureDate).Name("DepartureDate").TypeConverterOption.Format("yyyy-MM-dd");
            Map(f => f.DepartureAirport).Name("DepartureAirport");
            Map(f => f.ArrivalAirport).Name("ArrivalAirport");
            Map(f => f.BasePrice).Name("BasePrice");
        }
    }

    }

