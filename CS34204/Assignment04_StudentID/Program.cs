using System;
using System.Collections.Generic;

namespace Assignment04_StudentID
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================");
            Console.WriteLine("SALES SUMMARY PROGRAM");
            Console.WriteLine("============================");

            Console.Write("Enter sales: ");
            string input = Console.ReadLine() ?? "";

            // แยกข้อความด้วยจุลภาค (,)
            string[] rawItems = input.Split(',');

            List<decimal> validSales = new List<decimal>();
            int invalidCount = 0;


            foreach (string rawItem in rawItems)
            {
                string item = rawItem.Trim();


                if (decimal.TryParse(item, out decimal amount) && amount > 0)
                {
                    validSales.Add(amount);
                }
                else
                {
                    invalidCount++;
                    Console.WriteLine($"Invalid data: {(string.IsNullOrEmpty(item) ? "0" : item)}");
                }
            }


            if (validSales.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                return;
            }


            decimal total = 0;
            decimal max = validSales[0];
            decimal min = validSales[0];

            foreach (decimal sale in validSales)
            {
                total += sale;
                if (sale > max)
                {
                    max = sale;
                }
                if (sale < min)
                {
                    min = sale;
                }
            }

            decimal average = total / validSales.Count;


            Console.WriteLine("SALES SUMMARY");
            Console.WriteLine($"Valid records   : {validSales.Count}");
            Console.WriteLine($"Invalid records : {invalidCount}");
            Console.WriteLine($"Total sales     : {total:F2}");
            Console.WriteLine($"Average sales   : {average:F2}");
            Console.WriteLine($"Maximum sales   : {max:F2}");
            Console.WriteLine($"Minimum sales   : {min:F2}");

            decimal[] sortedSales = validSales.ToArray();
            Array.Sort(sortedSales);
            Array.Reverse(sortedSales);


            Console.WriteLine("Original sales:");
            for (int i = 0; i < validSales.Count; i++)
            {
                Console.Write($"{validSales[i]:F2}");
                if (i < validSales.Count - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();

            Console.WriteLine("Sorted sales (Descending):");
            for (int i = 0; i < sortedSales.Length; i++)
            {
                Console.Write($"{sortedSales[i]:F2}");
                if (i < sortedSales.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();

            Console.Write("Enter amount to search: ");
            string searchInput = (Console.ReadLine() ?? "").Trim();

            if (decimal.TryParse(searchInput, out decimal targetAmount))
            {
                int foundCount = 0;
                foreach (decimal sale in validSales)
                {
                    if (sale == targetAmount)
                    {
                        foundCount++;
                    }
                }
                Console.WriteLine($"Found: {foundCount} record(s)");
            }
            else
            {
                Console.WriteLine("Invalid search amount.");
            }
        }
    }
}
