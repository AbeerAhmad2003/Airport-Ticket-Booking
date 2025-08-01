using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using FTS.Models;
using FTS;
using FTS.Repositories;

internal class FlightRepository : IFlightRepository
{
    private readonly string _csvFilePath;

    public FlightRepository(string csvFilePath)
    {
        _csvFilePath = csvFilePath;
    }

    public List<Flight> GetAllFlights()
    {
        using var reader = new StreamReader(_csvFilePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        csv.Context.RegisterClassMap<FlightMap>();

        var records = csv.GetRecords<Flight>().ToList();
        return records;
    }

    public List<Flight> ImportFlightsFromFile(string importCsvFilePath)
    {
        using var reader = new StreamReader(importCsvFilePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        csv.Context.RegisterClassMap<FlightMap>();

        var importedFlights = csv.GetRecords<Flight>().ToList();
        return importedFlights;
    }

    public void AppendFlightsToFile(List<Flight> flights)
    {
        bool fileExists = File.Exists(_csvFilePath);
 
        using var stream = new FileStream(_csvFilePath, FileMode.Append, FileAccess.Write);
        using var writer = new StreamWriter(stream);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        csv.Context.RegisterClassMap<FlightMap>();

       
        if (!fileExists || new FileInfo(_csvFilePath).Length == 0)
        {
            csv.WriteHeader<Flight>();
            csv.NextRecord();
        }
        
        foreach (var flight in flights)
        {
            csv.WriteRecord(flight);
            csv.NextRecord();
        }
    }
}
