using System;
namespace Q3
{
    class Program
    {
        static void Main(string[] args)
        {
            int stock = 1000;
            int maxop = 0;
            int minop = 0;
            bool hasop= false;
            bool start = true;
            while (start)
            {
                Console.WriteLine("1-Deposit an amount");
                Console.WriteLine("2-Withdraw an amount");
                Console.WriteLine("3-Show Current Balance");
                Console.WriteLine("4-Exit");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        Console.WriteLine("Enter the amount to deposit:");
                        int depositAmount = int.Parse(Console.ReadLine());
                        if (depositAmount <= 0)
                        {
                            Console.WriteLine("Deposit amount cannot be negative.");
                            break;
                        }
                        else
                        {
                            Console.WriteLine($"Deposited Amount: {depositAmount}");
                            stock += depositAmount;
                        }
                        if (!hasop)
                        {
                            maxop = depositAmount;
                            minop = depositAmount;
                            hasop = true;
                        }
                        else
                        {
                            maxop = Math.Max(maxop, depositAmount);
                            minop = Math.Min(minop, depositAmount);
                        }
                        break;

                        case "2":
                        Console.WriteLine("Enter the amount to withdraw:");
                        int withdrawAmount = int.Parse(Console.ReadLine());
                        if (withdrawAmount <= 0)
                        {
                            Console.WriteLine("Withdraw amount cannot be negative.");
                            break;
                        }
                        if (withdrawAmount > stock)
                        {
                            Console.WriteLine("Insufficient balance.");
                            break;
                        }
                        else
                        {
                            Console.WriteLine($"Withdrawn Amount: {withdrawAmount}");
                            stock -= withdrawAmount;
                        }
                        if (!hasop)
                        {
                            maxop = withdrawAmount;
                            minop = withdrawAmount;
                            hasop = true;
                        }
                        else
                        {
                            maxop = Math.Max(maxop, withdrawAmount);
                            minop = Math.Min(minop, withdrawAmount);
                        }
                        break;
                        case "3":
                        Console.WriteLine("Current Balance: " + stock);
                        if (hasop)
                        {
                            Console.WriteLine("Maximum Operation: " + maxop);
                            Console.WriteLine("Minimum Operation: " + minop);
                        }
                        else
                        {
                            Console.WriteLine("No operations performed yet.");
                        }
                        break;
                        case "4":
                        start = false;
                        break;
                }
            }
        }
    }
}