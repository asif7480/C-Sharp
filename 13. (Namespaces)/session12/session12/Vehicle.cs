using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session12
{
    class Vehicle
    {
        public string Brand { get; set; }
        public string Color { get; set; }

        public Vehicle(string brand, string color)
        {
            Brand = brand;
            Color = color;
        }
    }
}
