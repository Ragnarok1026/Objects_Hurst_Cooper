using System.Security.Cryptography.X509Certificates;

namespace Objects_Hurst_Cooper
{
    internal class Program
    {
        // Main method - entry point of the program
        static void Main(string[] args)
        {
            // Create an instance of the Computer class
            Computer myComputer = new Computer("Dell", "Laptop", true);
            IBootUp bootUp = myComputer;
            Console.WriteLine(myComputer.Equals(bootUp));

            // Display the string representation of the computer
            Computer myOtherComputer = new Computer("Dell", "Laptop", true);
            Console.WriteLine(myComputer.Equals(myOtherComputer));

            // Demonstrate string immutability and comparison
            string myString = myComputer.ToString();
            string myOtherString = myString;

            // Strings are immutable, so this creates a new string in memory
            myString = "Hi!";

            // Display the strings
            Console.WriteLine(myString);
            Console.WriteLine(myOtherString);

            // Compare the strings and the computer's string representation
            Console.WriteLine(myString == myComputer.ToString());
            Console.WriteLine(myString == myOtherComputer.ToString());

            // Display the types of the objects
            Console.WriteLine(myComputer.GetType());
            Console.WriteLine(bootUp.GetType());

            // Toggle the power state of the other computer
            myOtherComputer.PowerOnOff();

            // Compare the strings again after toggling the power state
            Console.WriteLine(myString == myOtherComputer.ToString());
            Console.WriteLine(myString);
            Console.WriteLine(myOtherComputer.ToString());

            // Demonstrate some string methods
            Console.WriteLine(myString.Contains('i'));

            // Convert the string to uppercase
            Console.WriteLine(myString.ToUpper());



        }
    }
}
