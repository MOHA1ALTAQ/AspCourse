using System;
namespace Q5
{
    class Program
    {
        static void Main(string[] args)
        {

            int[] numbers = new int[6];
            for(int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"Number {i + 1}:");
                numbers[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("input how many times to draw ?");
            int k = int.Parse(Console.ReadLine());
            int count = 0; 
            while (count < k)
            {
                int lastElement = numbers[numbers.Length - 1];

                for (int i = numbers.Length - 1; i > 0; i--)
                {
                    numbers[i] = numbers[i - 1];
                }
                numbers[0] = lastElement;
                count++;
            }
            foreach (int i in numbers)
            {
                Console.WriteLine(i + " ");
            }
        }
    }
}