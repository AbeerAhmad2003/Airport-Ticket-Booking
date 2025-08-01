using FTS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Entities
{
    public class Booking
    {
        private static int staticId = 0;
        public int Id { get; private set; }
        public Flight Flight { get; set; } 
        public Passenger Passenger { get; set; }

        public FlightClass FlightClass { get; set; } 

        public DateTime BookingDate { get; set; } = DateTime.UtcNow;

        public Booking( Passenger passenger, FlightClass flightClass, Flight flight )
        {
            Id = ++staticId; 
            Passenger = passenger ?? throw new ArgumentNullException(nameof(passenger));
            FlightClass = flightClass;
            Flight = flight ?? throw new ArgumentNullException(nameof(flight));
        }
        public override string ToString()
        {
            return $"Booking ID: {Id}\n" +
                   $"Passenger: {Passenger.Name} ({Passenger.Email})\n" +
                   $"Flight: {Flight} \n" +
                   $"Class: {FlightClass}\n";
        }
    }

}
