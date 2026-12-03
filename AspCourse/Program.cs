namespace Q1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your email:");
            string email = Console.ReadLine();

            Console.WriteLine
                ($"Email is : {email}");

            int atIndex = email.IndexOf('@');
            int dotIndex = atIndex >= 0 ? email.IndexOf('.', atIndex) : -1;

            if (atIndex <= 0 || dotIndex == -1 || dotIndex == atIndex + 1 || dotIndex == email.Length - 1)
            {
                Console.WriteLine("Error: Invalid email address. It must contain '@' followed by a '.'");
                return;
            }
            string user = email.Substring(0, atIndex);
            string domain = email.Substring(atIndex + 1, dotIndex - atIndex - 1);
            string ext = email.Substring(dotIndex + 1);

            string result = string.Concat("User: ", user, " | Domain: ", domain, " | Ext: ", ext);
            Console.WriteLine(result);
        }
    }
}