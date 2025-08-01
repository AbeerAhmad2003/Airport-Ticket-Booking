using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.UI
{
    public static class InputHelper
    {
        public static int? GetIntInput(string prompt)
        {
            Console.Write($"{prompt}: ");
            if (int.TryParse(Console.ReadLine(), out int value))
                return value;

            Console.WriteLine("⚠️ Invalid input.");
            return null;
        }

        public static decimal? GetDecimalInput(string prompt)
        {
            Console.Write($"{prompt}: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal value))
                return value;

            Console.WriteLine("⚠️ Invalid input.");
            return null;
        }

        public static string GetStringInput(string prompt)
        {
            Console.Write($"{prompt}: ");
            return Console.ReadLine();
        }

        public static DateTime? GetDateInput(string prompt)
        {
            Console.Write($"{prompt} (MM-DD-YYYY): ");
            if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
                return date;

            Console.WriteLine("⚠️ Invalid date.");
            return null;
        }

        public static bool ConfirmAction(string action)
        {
            Console.Write($"Do you want to {action}? (y/n): ");
            var input = Console.ReadLine()?.ToLower();
            return input == "y";
        }
    }
}
