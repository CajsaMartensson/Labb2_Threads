using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_Threads
{
    internal class Obstacle
    {
        public static void EventHandler(int randomNumber, Car car)
        {
            if (randomNumber == 1) //1 av 50
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n{car.Name} behöver tanka, stannar i 15 sekunder...");
                Console.ForegroundColor = ConsoleColor.White;
                Thread.Sleep(15000);
            }
            else if (3 >= randomNumber) //2 av 50
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n{car.Name} behöver byta däck, stannar i 10 sekunder...");
                Console.ForegroundColor = ConsoleColor.White;
                Thread.Sleep(10000);
            }
            else if (8 >= randomNumber) //5 av 50
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n{car.Name} har fått en fågel på vindrutan, stannar i 5 sekunder...");
                Console.ForegroundColor = ConsoleColor.White;
                Thread.Sleep(5000);

            }
            else if (18 >= randomNumber) //10 av 50
            {
                //Fixa så det blir rätt med hastighet
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n{car.Name} har motorfel, hastigheten sänks till {car.Speed - 1} km/h...");
                Console.ForegroundColor = ConsoleColor.White;

                car.Speed--;
            }
        }
    }
}

