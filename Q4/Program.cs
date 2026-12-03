using System;
namespace Q4
{
    class Program
    {
        static void Main(string[] args)
        {

            string[] fullnames = new string[4];
            string[] ids = new string[4];

            for (int i = 0; i < fullnames.Length; i++)
            {
                
                Console.WriteLine($"Enter name {i + 1}:");
                fullnames[i] = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(fullnames[i]) || !fullnames[i].Contains(' '))
                {
                    Console.WriteLine("Error: Please enter a valid full name (first and last name).");
                    i--; 
                }
            }
            for (int i = 0; i < fullnames.Length; i++)
            {
                int singlecout = fullnames[i].IndexOf(' ');
                string firstname = fullnames[i].Substring(0, singlecout);
                string lastname = fullnames[i].Substring(singlecout + 1);
                int length = Math.Min(3, firstname.Length);
                string shortfirst = firstname.Substring(0, length);
                ids[i] = string.Concat(lastname , "_" , shortfirst);
            }
            foreach (string id in ids) 
            {
                Console.WriteLine(id + " ");
            }
        }
    }
}