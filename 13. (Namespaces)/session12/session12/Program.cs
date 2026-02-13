using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car c1 = new Car("lexus", "white");
            Car c2 = new Car("Toyota", "black");

            Bike b1 = new Bike("Honda", "red");

            Console.WriteLine(c1.Brand);
            Console.WriteLine(c2.Brand);
            Console.WriteLine(b1.Brand);
            Console.ReadLine();
        }
    }

}
