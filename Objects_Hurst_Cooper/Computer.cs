using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects_Hurst_Cooper
{
    //Computer class that implements the IBootUp interface
    internal class Computer : IBootUp
    {
        // Auto-implemented properties for Brand, Type, and IsOn
        public string Brand { get; set; }
        public string Type { get; set; }
        public bool IsOn { get; set; }

        // Method to toggle the power state of the computer
        public void PowerOnOff()
        {
            IsOn = !IsOn;
            Console.WriteLine(IsOn ? "The computer is booting up!" : "The computer is shutting down!");
        }
        // Constructor to initialize the properties
        public Computer(string brand, string type, bool isOn)
        {
            Brand = brand;
            Type = type;
            IsOn = isOn;
        }
        // Override of the Equals method to compare two Computer objects
        public override string ToString()
        {
            return $"This computer is made by {Brand}, and is a {Type} computer, and it is on: {IsOn}";
        }
    }
}
