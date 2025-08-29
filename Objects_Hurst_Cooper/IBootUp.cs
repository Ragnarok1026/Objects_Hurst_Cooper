using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects_Hurst_Cooper
{
    // Interface defining a contract for booting up functionality
    internal interface IBootUp
    {
        bool IsOn { get; set; }

        public void PowerOnOff()
        {

        }
    }
}
