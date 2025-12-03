using System;
using System.Collections.Generic;
using System.Linq;

namespace WorkshopSolution
{
    // TASK 1 
    public class Rectangle
    {
        public double Length { get; set; }
        public double Breadth { get; set; }

        public double Area => Length * Breadth;
        public double Perimeter => 2 * (Length + Breadth);

        public override string ToString() => $"Area: {Area}, Perimeter: {Perimeter}";
    }

    //  TASK 2 
    public delegate int Calculate(int a, int b);
    public delegate double DiscountStrategy(double price);

    class Program
    {
        public static int Add(int a, int b) => a + b;
        public static int Subtract(int a, int b) => a - b;

        // Discount methods
        public static double FestivalDiscount(double price) => price * 0.80;
        public static double SeasonalDiscount(double price) => price * 0.90;
        public static double NoDiscount(double price) => price;

        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            => strategy(originalPrice);

        // TASK 3
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (var num in numbers)
                if (condition(num))
                    Console.Write(num + " ");
            Console.WriteLine();
        }

        //  MAIN 
        static void Main(string[] args)
        {
            Console.WriteLine("\n========= TASK 1 =========");
            Rectangle rect = new Rectangle { Length = 5, Breadth = 3 };
            Console.WriteLine(rect);

            Console.WriteLine("\n========= TASK 2 =========");
            Calculate calc = Add;
            Console.WriteLine("Add: " + calc(10, 5));

            calc = Subtract;
            Console.WriteLine("Subtract: " + calc(10, 5));

            Console.WriteLine("\n========= TASK 2.1 =========");
            double price = 1000;
            Console.WriteLine("Festival Discount: " + CalculateFinalPrice(price, FestivalDiscount));
            Console.WriteLine("Seasonal Discount: " + CalculateFinalPrice(price, SeasonalDiscount));
            Console.WriteLine("No Discount: " + CalculateFinalPrice(price, NoDiscount));

            Console.WriteLine("Lambda 30% Discount: " +
                CalculateFinalPrice(price, p => p * 0.70));

            // TASK 3 
            Console.WriteLine("\n========= TASK 3 =========");
            int[] nums = { 5, 10, 12, 15, 21, 30 };

            Console.Write("Even: ");
            ProcessNumbers(nums, n => n % 2 == 0);

            Console.Write("Greater than 10: ");
            ProcessNumbers(nums, n => n > 10);

            // TASK 4 
            Console.WriteLine("\n========= TASK 4 =========");

            // Select
            List<int> list = new List<int> { 1, 2, 3, 4, 5 };
            var squared = list.Select(x => x * x).ToList();
            Console.WriteLine("Squared: " + string.Join(", ", squared));

            // Books
            List<Book> books = new()
            {
                new Book { Name = "Book A", Price = 800 },
                new Book { Name = "Book B", Price = 1500 },
                new Book { Name = "Book C", Price = 2500 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000);
            Console.WriteLine("Premium Books:");
            foreach (var b in premiumBooks)
                Console.WriteLine($"- {b.Name}: {b.Price}");

            // Students
            List<Student> students = new()
            {
                new Student { Name = "Rohan" },
                new Student { Name = "Abhishek" },
                new Student { Name = "Sujal" }
            };

            var sorted = students.OrderBy(s => s.Name);
            Console.WriteLine("Sorted Students:");
            foreach (var s in sorted) Console.WriteLine(s.Name);

            // TASK 5
            Console.WriteLine("\n========= TASK 5 =========");

            List<CashierSales> sales = new()
            {
                new CashierSales{ CashierName="A", Sales=5000 },
                new CashierSales{ CashierName="B", Sales=7000 },
                new CashierSales{ CashierName="C", Sales=9000 }
            };

            Console.WriteLine("Total Cashiers: " + sales.Count());
            Console.WriteLine("Total Sales: " + sales.Sum(s => s.Sales));
            Console.WriteLine("Highest: " + sales.Max(s => s.Sales));
            Console.WriteLine("Lowest: " + sales.Min(s => s.Sales));
            Console.WriteLine("Average: " + sales.Average(s => s.Sales));

            // Applicants
            List<Applicant> applicants = new()
            {
                new Applicant{Name="A", Age=17},
                new Applicant{Name="B", Age=19},
                new Applicant{Name="C", Age=21}
            };

            Console.WriteLine("Any under 18? " + applicants.Any(a => a.Age < 18));
            Console.WriteLine("All above 16? " + applicants.All(a => a.Age > 16));

            // Music
            List<Song> songs = new()
            {
                new Song{ Title="S1", Duration=120},
                new Song{ Title="S2", Duration=360},
                new Song{ Title="S3", Duration=500}
            };

            Console.WriteLine("First Song: " + songs.First().Title);
            Console.WriteLine("Last Song: " + songs.Last().Title);
            Console.WriteLine("First Above 4 min: " + songs.First(s => s.Duration > 240).Title);

            var safe = songs.FirstOrDefault(s => s.Duration > 600);
            Console.WriteLine("First above 10 min: " + (safe?.Title ?? "Not Found"));

            //  TASK 6 
            Console.WriteLine("\n========= TASK 6 =========");

            List<Tour> tours = new()
            {
                new Tour{ CustomerName="A", Destination="Dubai", Price=20000, DurationInDay=5, IsInternational=true },
                new Tour{ CustomerName="B", Destination="Pokhara", Price=8000, DurationInDay=3, IsInternational=false },
                new Tour{ CustomerName="C", Destination="Thailand", Price=15000, DurationInDay=6, IsInternational=true }
            };

            var filtered = tours
                .Where(t => t.Price > 10000 && t.DurationInDay > 4)
                .Select(t => new
                {
                    t.CustomerName,
                    t.Destination,
                    Category = t.IsInternational ? "International" : "Domestic",
                    t.Price
                })
                .OrderBy(t => t.Category)
                .ThenBy(t => t.Price);

            Console.WriteLine("Filtered Tours:");
            foreach (var t in filtered)
                Console.WriteLine($"{t.CustomerName} | {t.Destination} | {t.Category} | Rs {t.Price}");
        }
    }

    // FIXED CLASS DEFINITIONS 
    public class Book
    {
        public string Name { get; set; } = "";
        public double Price { get; set; }
    }

    public class Student
    {
        public string Name { get; set; } = "";
    }

    public class CashierSales
    {
        public string CashierName { get; set; } = "";
        public double Sales { get; set; }
    }

    public class Applicant
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
    }

    public class Song
    {
        public string Title { get; set; } = "";
        public int Duration { get; set; }
    }

    public class Tour
    {
        public string CustomerName { get; set; } = "";
        public string Destination { get; set; } = "";
        public double Price { get; set; }
        public int DurationInDay { get; set; }
        public bool IsInternational { get; set; }
    }
}
