using System;
namespace Q9
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] A = new int[4];
            int[] B = new int[4];
            int[] C = new int[8];
            int evensum = 0;
            int oddsum = 0;
            for (int i = 0; i < A.Length; i++)
            {
                Console.WriteLine($"Enter element {i + 1} of array A:");
                A[i] = Convert.ToInt32(Console.ReadLine());
            }
            for (int i = 0; i < B.Length; i++)
            {
                Console.WriteLine($"Enter element {i + 1} of array B:");
                B[i] = Convert.ToInt32(Console.ReadLine());
            }
            for (int i = 0; i < A.Length; i++)
            {
                C[2 * i] = A[i];
                C[2 * i + 1] = B[i];
            }
            for (int i = 0; i < C.Length; i++)
            {
                if (i % 2 == 0)
                {
                    evensum += C[i];
                }
                else
                {
                    oddsum += C[i];
                }
            }

            Console.Write("Merged: ");

            foreach (int c in C)
            {
                Console.WriteLine(c + " ");
            }
            Console.WriteLine($"Even-Index Sum: {evensum} | Odd-Index Sum: {oddsum}");

        }
    }
}