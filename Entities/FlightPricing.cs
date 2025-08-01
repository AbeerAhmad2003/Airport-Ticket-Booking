using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Models
{
    public static  class FlightPricing
    {
        public static readonly Dictionary<FlightClass,decimal> ClassPriceMultipliers = new()
    {
        { FlightClass.Economy, 1.0m },
        { FlightClass.Business, 1.5m },
        { FlightClass.FirstClass, 2.0m }
    };
    }
}
