using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects_Hurst_Cooper
{
    internal class Computer : IBootUp
    {
        public string Brand { get; set; }
        public string Type { get; set; }
        public bool IsOn { get; set; }
        public void PowerOnOff()
        {
            IsOn = !IsOn;
            Console.WriteLine(IsOn ? "The computer is booting up!" : "The computer is shutting down!");
        }
        public Computer(string brand, string type, bool isOn)
        {
            Brand = brand;
            Type = type;
            IsOn = isOn;
        }
        public override string ToString()
        {
            return $"This computer is made by {Brand}, and is a {Type} computer, and it is on: {IsOn}";
        }
    }
}
