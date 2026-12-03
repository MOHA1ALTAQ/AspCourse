using System;
namespace Q2
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] number = new int[6];
            for (int i = 0; i < number.Length; i++)
            {
                Console.WriteLine($"Number {i + 1}:");
                number[i] = int.Parse(Console.ReadLine());
            }
            int MaxGap = 0;
            int number1 = number[0];
            int number2 = number[1];

            for (int i = 0; i < number.Length - 1; i++)
            {
                int a = number[i];
                int b = number[i + 1];
                int gap = Math.Max(a , b) - Math.Min(a, b);
                if (gap > MaxGap)
                {
                    MaxGap = gap;
                    number1 = a;
                    number2 = b;
                }
            }
            Console.WriteLine($"Max Gap: {MaxGap} (between {number1} and {number2})");
        }
    }
}