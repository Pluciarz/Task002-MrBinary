using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PanBinarny.Models
{
    public class Trip
    {
        public int Distance { get; init; }
        public DateTime Date { get; init; }

        public Trip(string linia)
        {
            string[] pola = linia.Split('\t');
            this.Distance = int.Parse(pola[1]);
            this.Date = DateTime.Parse(pola[0]);
        }
        public static Trip[] GetTrips(string sciezka)
        {
            var lines = File.ReadAllLines("lpg.txt");
            var arr = new Trip[lines.Length - 1];

            for (var i = 1; i < lines.Length; i++)
            {
                var o = new Trip(lines[i]);
                arr[i - 1] = o;
                Console.WriteLine($"Data: {o.Date} Dystans: {o.Distance}");
            }

            return arr;
        }
    }
}
