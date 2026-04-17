namespace Labb2_Threads
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv \"status\" eller tryck enter för att se status");
            Console.WriteLine("------------------------------------------------------");

            Race.StartRace();

            while (!Race.RaceFinished)
            {
                //Boolean som kollar ifall en tangenttryck är nedtryckt eller inte, så inte programmet låser sig på en console.readkey();
                if (Console.KeyAvailable)
                {

                string input = Console.ReadLine();
               
                    if (input.ToLower() == "status" || string.IsNullOrEmpty(input))
                    {
                        Race.GetInfo();
                    }
                }
            }
        }
    }
}
