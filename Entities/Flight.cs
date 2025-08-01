using FTS.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Models
{
    public class Flight
    {
        private static int staticId = 0;

        private int _id;
        public int Id
        {
            get => _id;
            set
            {
                _id = value;
                if (_id > staticId)
                {
                    staticId = _id; 
                }
            }
        }

        [PropertyType("Free Text"), ValidationRule("Required")]
        public string DepartureCountry { get; set; }

        [PropertyType("Free Text"), ValidationRule("Required")]
        public string DestinationCountry { get; set; }

        [PropertyType("Date Time"), ValidationRule("Required, Allowed Range: Today to Future")]
        public DateTime DepartureDate { get; set; }

        [PropertyType("Free Text"), ValidationRule("Required")]
        public string DepartureAirport { get; set; }

        [PropertyType("Free Text"), ValidationRule("Required")]
        public string ArrivalAirport { get; set; }

       
        public decimal BasePrice { get; set; }
        public decimal EconomyPrice => Math.Round(BasePrice * FlightPricing.ClassPriceMultipliers[FlightClass.Economy], 2);
        public decimal BusinessPrice => Math.Round(BasePrice * FlightPricing.ClassPriceMultipliers[FlightClass.Business], 2);
        public decimal FirstClassPrice => Math.Round(BasePrice * FlightPricing.ClassPriceMultipliers[FlightClass.FirstClass], 2);

        public Flight()
        {
          
        }

        public Flight(string departureCountry, string destinationCountry, DateTime departureDate,
                       string departureAirport, string arrivalAirport, decimal basePrice)
        {
            Id = ++staticId;
            DepartureCountry = departureCountry;
            DestinationCountry = destinationCountry;
            DepartureDate = departureDate;
            DepartureAirport = departureAirport;
            ArrivalAirport = arrivalAirport;
            BasePrice = basePrice;
        }

        public override string ToString()
        {
            return $"""
        Flight ID: {Id}
        From: {DepartureCountry} ({DepartureAirport}) 
        To: {DestinationCountry} ({ArrivalAirport})
        Date: {DepartureDate:yyyy-MM-dd}
        Economy Price: ${EconomyPrice:F2}
        Business Price: ${BusinessPrice:F2}
        First Class Price: ${FirstClassPrice:F2}
        """;
        }
    }



}

