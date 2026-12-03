using System;
namespace Q8
{
    class Program
    {
        static void Main(string[] args)
        {
            int count = 0;

            Console.WriteLine("Enter a sentence:");
            string sentence = Console.ReadLine();
            Console.WriteLine("Enter a word to find its occurrences:");
            string word = Console.ReadLine();
            int index = sentence.IndexOf(word);
            while (index != -1)
            {
                count++;
                sentence = sentence.Substring(index + word.Length);
                index = sentence.IndexOf(word);
            }
            if (count == 0)
            {
                Console.WriteLine("The word does not exist in the sentence.");
            }
            else
            {
                Console.WriteLine($"The word '{word}' occurs {count} times in the sentence.");
            }
        }
    }
}