using FTS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Repositories
{
    internal interface IFlightRepository
    {
        List<Flight> GetAllFlights();
        List<Flight> ImportFlightsFromFile(string importCsvFilePath);
        void AppendFlightsToFile(List<Flight> flights);


    }
}
