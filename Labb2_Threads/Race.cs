namespace Labb2_Threads
{

    internal class Race
    {
        public static bool RaceFinished { get; set; } = false;

        public static double raceDistance = 5000;
        private static readonly Random _random = new Random();
        public static ICollection<Car> cars = new List<Car>();
        public static Dictionary<Car, TimeSpan> finishedCars = new Dictionary<Car, TimeSpan>();


        public static void StartRace()
        {
            cars.Add(new Car("Racerbil"));
            cars.Add(new Car("Tantbil"));
            cars.Add(new Car("CajsasBil"));


            List<Thread> threads = new List<Thread>();

            foreach (var car in cars)
            {
                Thread thread = new Thread(() => Drive(car));

                threads.Add(thread);
                thread.Start();
            }
        }

        public static void Drive(Car car)
        {
            DateTime startTime = DateTime.Now;

            var seconds = 0;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n{car.Name} har startat!");
            Console.ForegroundColor = ConsoleColor.White;

            while (car.DistanceTraveled < raceDistance)
            {
                Thread.Sleep(1000);
                seconds += 1;

                //Hur många km bilen kör på en sekund (eftersom det går 3600 sekunder på en timme). GÅnger 1000 för att göra dessa km till meter --> m/s

                car.DistanceTraveled += car.Speed / 3600.0 * 1000;

                if (seconds % 10 == 0)
                {
                    var randomNumber = _random.Next(1, 51);

                    Obstacle.EventHandler(randomNumber, car);
                }
            }

            if (car.DistanceTraveled >= raceDistance)
            {
                var finishTime = DateTime.Now - startTime;

                lock (finishedCars)
                {
                    finishedCars.Add(car, finishTime);
                }

                if (finishedCars.Count == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n{car.Name} vann!");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n{car.Name} gick i mål på plats {finishedCars.Count}");
                    Console.ForegroundColor = ConsoleColor.White;
                }

                if (finishedCars.Count == cars.Count)
                {
                    RaceFinished = true;

                    GetResult();
                }
            }
        }

        public static void GetInfo()
        {
            foreach (var car in cars)
            {
                Console.WriteLine($"{car.Name} - {car.Speed} km/h. Distans: {(car.DistanceTraveled / 1000):f2} km");
            }
        }

        public static void GetResult()
        {
            var winningResulst = finishedCars.OrderBy(c => c.Value).ToList();

            Console.WriteLine("-----RESULTAT-----");
            for (int i = 0; i < winningResulst.Count; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine($"  {i + 1}: {winningResulst[i].Key.Name} - {(winningResulst[i].Value.TotalMinutes):f2} minuter");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
    }
}
