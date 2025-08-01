using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Entities
{
    public class Passenger
    {
        private static int staticId = 0;

        public int Id { get; private set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public List<Booking> Bookings { get; set; } = new List<Booking>();

        public Passenger(string name, string email)
        {
            Id = ++staticId;
            Name = name;
            Email = email;
        }
    }
}
