using System;
namespace Q7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("you have just 3 attempts");
            bool accepted = false;
            int attempts = 3;
            while (attempts > 0 && !accepted)
            {

                Console.WriteLine("Enter your password: ");
                Console.WriteLine("Your password must be at least 8 characters: ");
                Console.WriteLine("Password must contain @ mark or #: ");
                Console.WriteLine("Password mustn't contain space: ");
                Console.WriteLine($"You have {attempts} attempts left.");
                string password = Console.ReadLine();
                int atmark = password.IndexOf("@");
                int hashmark = password.IndexOf("#");
                int space = password.IndexOf(" ");

                if (password.Length < 8)
                {
                    Console.WriteLine("invalid password must be at least 8 characters");
                }
                else if (atmark == -1 && hashmark == -1)
                {
                    Console.WriteLine("invalid password must contain @ mark or #");
                }
                else if (space != -1)
                {
                    Console.WriteLine("invalid password mustn't contain space");
                }
                else
                {
                    accepted = true;
                    Console.WriteLine("Password accepted.");
                }
                
                attempts--;

            }
            if (!accepted)
            {
                Console.WriteLine("You have used all attempts. Access denied.");
            }
        }
    }   
}