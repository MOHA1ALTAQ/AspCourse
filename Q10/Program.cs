using System;

namespace Q10
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] products = { "Mouse:25", "Keyboard:60", "Monitor:210", "Cable:10", "Headset:45" };

            Console.Write("Enter discount tier (A, B, C): ");
            string tier = Console.ReadLine().ToUpper();

            double discount = 0;
            string tierLabel = "";

            switch (tier)
            {
                case "A":
                    discount = 0.20;
                    tierLabel = "A (20%)";
                    break;
                case "B":
                    discount = 0.10;
                    tierLabel = "B (10%)";
                    break;
                case "C":
                    discount = 0;
                    tierLabel = "C (0%)";
                    break;
                default:
                    discount = 0;
                    tierLabel = tier + " (0%)";
                    break;
            }

            double total = 0;
            double highest = 0;
            double lowest = double.MaxValue;
            string separator = "";

            Console.WriteLine("Discount Tier: " + tierLabel);

            foreach (string item in products)
            {
                int colonIndex = item.IndexOf(":");
                string name = item.Substring(0, colonIndex);
                double price = double.Parse(item.Substring(colonIndex + 1));

                double finalPrice = price * (1 - discount);

                Console.Write(string.Concat(separator, name, " -> ", finalPrice));
                separator = " | ";

                total += finalPrice;
                highest = Math.Max(highest, finalPrice);
                lowest = Math.Min(lowest, finalPrice);
            }

            Console.WriteLine();
            Console.WriteLine($"Total: {total} | Highest: {highest} | Lowest: {lowest}");
        }
    }
}