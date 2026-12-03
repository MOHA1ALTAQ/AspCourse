using System;
namespace Q6
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] marks = new int[8];
            for (int i = 0; i < marks.Length; i++)
            {
                Console.WriteLine("Enter the mark for student " + (i + 1) + ": ");
                marks[i] = Convert.ToInt32(Console.ReadLine());
            }
            int excellent = 0;
            int veryGood = 0;
            int good = 0;
            int pass = 0;
            int fail = 0;
            int max = 0;
            int min = 100;
            int passSum = 0;
            int passCount = 0;


            foreach (int mark in marks)
            {
                switch (mark / 10)
                {
                    case 10:
                    case 9:
                        excellent++;
                        break;
                    case 8:
                        veryGood++;
                        break;
                    case 7:
                        good++;
                        break;
                    case 6:
                        pass++;
                        break;
                    default:
                        fail++;
                        break;
                }
                max = Math.Max(max, mark);
                min = Math.Min(min, mark);
                passSum += mark >= 60 ? mark : 0;
                passCount += mark >= 60 ? 1 : 0;
            }
            double avg = passCount > 0 ? passSum / (double)passCount : 0;
            Console.WriteLine($"Excellent: {excellent} | Very Good: {veryGood} | Good: {good} | Pass: {pass} | Fail: {fail}");
            Console.WriteLine($"Max: {max} | Min: {min} | Average of Passing Marks: {avg}");
        }
    }
}