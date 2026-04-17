using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_Threads
{
    internal class Car
    {
        public string Name { get; set; } = string.Empty;
        public int Speed { get; set; }
        public double DistanceTraveled { get; set; }

        public Car(string name)
        {
            Name = name;
            Speed = 120;
            DistanceTraveled = 0;
        }
    }
}
