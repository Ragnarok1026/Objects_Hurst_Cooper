using System.Security.Cryptography.X509Certificates;

namespace Objects_Hurst_Cooper
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computer myComputer = new Computer("Dell", "Laptop", true);
            IBootUp bootUp = myComputer;
            Console.WriteLine(myComputer.Equals(bootUp));

            Computer myOtherComputer = new Computer("Dell", "Laptop", true);
            Console.WriteLine(myComputer.Equals(myOtherComputer));

            string myString = myComputer.ToString();
            string myOtherString = myString;

            myString = "Hi!";

            Console.WriteLine(myString);
            Console.WriteLine(myOtherString);


            Console.WriteLine(myString == myComputer.ToString());
            Console.WriteLine(myString == myOtherComputer.ToString());

            Console.WriteLine(myComputer.GetType());
            Console.WriteLine(bootUp.GetType());

            myOtherComputer.PowerOnOff();

            Console.WriteLine(myString == myOtherComputer.ToString());
            Console.WriteLine(myString);
            Console.WriteLine(myOtherComputer.ToString());


            Console.WriteLine(myString.Contains('i'));

            Console.WriteLine(myString.ToUpper());



        }
    }
}
