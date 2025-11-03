using PanBinarny.Models;

namespace PanBinarny
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var Trips = Trip.GetTrips("lpg.txt");
            if (args.Length > 0)
            {
                var numerZadania = args[0];
                switch (numerZadania)
                {
                    case 1:
                    //wyświetl wynik zadania 1
                    case 2:
                        //wyświetl wynik zadania 2
                }
            }

            else
            {
                //Wyświetl wszystkie wyniki
            }
        }
    }
    }
}
