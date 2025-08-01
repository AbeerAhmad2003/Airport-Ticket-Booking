using CsvHelper;
using FTS.Models;
using FTS.Repositories;
using FTS.Services;
using FTS.UI;
using System.Globalization;

namespace FTS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string mainCsvPath = @"C:\Users\Asus\Desktop\FTS\flight.csv"; 
            string importCsvPath = @"C:\Users\Asus\Desktop\FTS\uplouded.csv"; 

            IFlightRepository flightRepo = new FlightRepository(mainCsvPath);
            IFlightService flightService = new FlightService(flightRepo);
            IBookingService bookingService = new BookingService(flightService);


            var flightRepository = new FlightRepository(mainCsvPath);

            PassengerMenu passengerMenu = new PassengerMenu(flightService, bookingService);
            ManagerMenu managerMenu = new ManagerMenu(bookingService, flightService);

            while (true)
            {
                Console.WriteLine("Welcome! Are you a:");
                Console.WriteLine("1. Passenger");
                Console.WriteLine("2. Manager");
                Console.WriteLine("0. Exit");
                Console.Write("Enter choice: ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        passengerMenu.Show();
                        break;
                    case "2":
                        managerMenu.Show();
                        break;
                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }





                // var flightService = new FlightService(flightRepository);

                // var bookingService = new BookingService(flightService);
                //var passmenu=new  PassengerMenu(flightService, bookingService);
                // passmenu.Show();


                //var validationResults = service.ImportAndValidateFlights(importCsvPath);

                //foreach (var (flight, errors) in validationResults)
                //{
                //    Console.WriteLine($"Flight ID: {flight.Id}, From: {flight.DepartureCountry} To: {flight.DestinationCountry}");
                //    if (errors.Count == 0)
                //    {
                //        Console.WriteLine("  Valid flight.");
                //    }
                //    else
                //    {
                //        Console.WriteLine("  Errors:");
                //        foreach (var error in errors)
                //        {
                //            Console.WriteLine("   - " + error);
                //        }
                //    }
                //}

                // Console.ReadLine();
                //Passenger passenger1 = new Passenger("Abeer Ahmad", "abeer@gmail.com");
                //Passenger passenger2 = new Passenger("Yousef Daragmeh", "yousef@gmail.com");
                //Passenger passenger3 = new Passenger("Lina Saeed", "lina@gmail.com");
                //var flights=service.GetAllFlights();
                //Booking booking1 = new Booking(passenger1, FlightClass.FirstClass, flights[0]);
                //Booking booking2 = new Booking(passenger1, FlightClass.FirstClass, flights[1]);
                //Booking booking3 = new Booking(passenger1, FlightClass.FirstClass, flights[2]);
                //Booking booking4 = new Booking(passenger2, FlightClass.FirstClass, flights[0]);
                //Booking booking5 = new Booking(passenger2, FlightClass.Business, flights[1]);
                //Booking booking6 = new Booking(passenger2, FlightClass.Business, flights[2]);
                //IBookingService bookingService= new BookingService(service);
                //bookingService.AddBooking(booking1);
                //bookingService.AddBooking(booking2);
                //bookingService.AddBooking(booking3);
                //bookingService.AddBooking(booking4);
                //bookingService.AddBooking(booking5);
                //bookingService.AddBooking(booking6);
                //var filters = bookingService.FilterBookings(new BookingFilter { FlightClass= FlightClass.FirstClass });
                //Console.WriteLine(filters.Count);
                //foreach(var filter in filters)
                //{
                //    Console.WriteLine(filter);
                //}


            }

    }
}

