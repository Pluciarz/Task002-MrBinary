using System;
using System.IO;
using PanBinarny.Models;
using System.Globalization;
using System.Collections.Generic;

namespace PanBinarny
{
    class Program
    {
        const double Pb95TankCapacity = 45.0;
        const double LpgTankCapacity = 30.0;
        const double Pb95ConsumptionPer100 = 6.0;
        const double LpgConsumptionPer100 = 9.0; 

        const double LpgRefillThreshold = 5.0;
        const double LpgMorningCheckForTask4 = 5.25;
        const double Pb95ThursdayRefillThreshold = 40.0;

        const double LpgPrice = 2.59;
        const double Pb95Price = 5.89;
        const double GasInstallationCost = 3000.0;

        class SimulationResults
        {
            public int Pb95Tankings;
            public int LpgTankings;
            public int DaysOnlyLpg;
            public DateTime? FirstDateLpgMorningBelow525;
            public double TotalLpgConsumed;
            public double TotalPb95Consumed;
            public double CostWithGas;
            public double CostOnlyPb95;
            public string? BetterOption;
        }

        static SimulationResults SimulateFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Plik {filePath} nie znaleziony w katalogu uruchomieniowym.");
            }

            var lines = File.ReadAllLines(filePath);

            var trips = new List<Trip>();
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split('\t');
                if (parts.Length < 2) continue;
                DateTime date = DateTime.Parse(parts[0]);
                double distance = Double.Parse(parts[1]);
                trips.Add(new Trip(date, distance));
            }

            var fuel = new FuelState(Pb95TankCapacity, LpgTankCapacity);

            var result = new SimulationResults();
            result.Pb95Tankings = 0;
            result.LpgTankings = 0;
            result.DaysOnlyLpg = 0;
            result.FirstDateLpgMorningBelow525 = null;
            result.TotalLpgConsumed = 0.0;
            result.TotalPb95Consumed = 0.0;

            for (int i = 0; i < trips.Count; i++)
            {
                var trip = trips[i];

                double morningPb = fuel.Pb95Level;
                double morningLpg = fuel.LpgLevel;

                if (!result.FirstDateLpgMorningBelow525.HasValue && morningLpg <= LpgMorningCheckForTask4)
                {
                    result.FirstDateLpgMorningBelow525 = trip.Date;
                }

                double lpgUsed = 0.0;
                double pb95Used = 0.0;

                if (morningLpg > 15.0)
                {
                    lpgUsed = (LpgConsumptionPer100 * trip.DistanceKm) / 100.0;
                    pb95Used = 0.0;
                }
                else
                {
                    double halfDistance = trip.DistanceKm / 2.0;
                    lpgUsed = (LpgConsumptionPer100 * halfDistance) / 100.0;
                    pb95Used = (Pb95ConsumptionPer100 * halfDistance) / 100.0;
                }

                fuel.LpgLevel -= lpgUsed;
                fuel.Pb95Level -= pb95Used;

                if (pb95Used == 0.0)
                {
                    result.DaysOnlyLpg += 1;
                }

                result.TotalLpgConsumed += lpgUsed;
                result.TotalPb95Consumed += pb95Used;

                if (fuel.LpgLevel < LpgRefillThreshold)
                {
                    fuel.LpgLevel = LpgTankCapacity;
                    result.LpgTankings += 1;
                }

                if (trip.Date.DayOfWeek == DayOfWeek.Thursday)
                {
                    if (fuel.Pb95Level < Pb95ThursdayRefillThreshold)
                    {
                        fuel.Pb95Level = Pb95TankCapacity;
                        result.Pb95Tankings += 1;
                    }
                }

            }

            double costWithGas = GasInstallationCost + (result.TotalLpgConsumed * LpgPrice) + (result.TotalPb95Consumed * Pb95Price);

            double totalDistance = 0.0;
            foreach (var t in trips) totalDistance += t.DistanceKm;
            double pb95OnlyConsumed = (Pb95ConsumptionPer100 * totalDistance) / 100.0;
            double costOnlyPb95 = pb95OnlyConsumed * Pb95Price;

            string better = (costOnlyPb95 < costWithGas) ? "Pb95" : "LPG";

            result.CostWithGas = Math.Round(costWithGas, 2);
            result.CostOnlyPb95 = Math.Round(costOnlyPb95, 2);

            result.BetterOption = better;

            result.TotalLpgConsumed = Math.Round(result.TotalLpgConsumed, 2);
            result.TotalPb95Consumed = Math.Round(result.TotalPb95Consumed, 2);

            return result;
        }

        static void Main(string[] args)
        {
            if (args.Length > 0)
            {
                int taskNumber;
                if (!Int32.TryParse(args[0], out taskNumber))
                {
                    Console.WriteLine("Wprowadzona wartość nie jest liczbą całkowitą");
                    return;
                }

                if (taskNumber < 1 || taskNumber > 7)
                {
                    Console.WriteLine("Nie ma takiego zadania");
                    return;
                }

                var results = SimulateFromFile("lpg.txt");

                switch (taskNumber)
                {
                    case 1:
                        Console.WriteLine(results.Pb95Tankings);
                        break;
                    case 2:
                        Console.WriteLine(results.LpgTankings);
                        break;
                    case 3:
                        Console.WriteLine(results.DaysOnlyLpg);
                        break;
                    case 4:
                        if (results.FirstDateLpgMorningBelow525.HasValue)
                            Console.WriteLine(results.FirstDateLpgMorningBelow525.Value.ToString("dd-MM-yyyy"));
                        else
                            Console.WriteLine("Brak");
                        break;
                    case 5:
                        Console.WriteLine(results.CostWithGas.ToString("F2"));
                        break;
                    case 6:
                        Console.WriteLine(results.CostOnlyPb95.ToString("F2"));
                        break;
                    case 7:
                        Console.WriteLine(results.BetterOption);
                        break;
                }

                return;
            }

            var allResults = SimulateFromFile("lpg.txt");

            Console.WriteLine("Zadania 1 i 2:");
            Console.WriteLine($"    - Liczba tankowań Pb95: {allResults.Pb95Tankings}");
            Console.WriteLine($"    - Liczba tankowań LPG: {allResults.LpgTankings}");
            Console.WriteLine();
            Console.WriteLine("Zadanie 3:");
            Console.WriteLine($"    - Liczba dni tylko na LPG: {allResults.DaysOnlyLpg}");
            Console.WriteLine();
            Console.WriteLine("Zadanie 4:");
            if (allResults.FirstDateLpgMorningBelow525.HasValue)
            {
                Console.WriteLine($"    - Poziom LPG spadł poniżej 5,25 l w dniu {allResults.FirstDateLpgMorningBelow525.Value.ToString("dd-MM-yyyy")}");
            }
            else
            {
                Console.WriteLine("    - Poziom LPG nigdy nie spadł poniżej 5,25 l w żadnym porannym pomiarze");
            }
            Console.WriteLine();
            Console.WriteLine("Zadanie 5 i 6:");
            Console.WriteLine($"    - Koszt eksploatacji z instalacją gazową: {allResults.CostWithGas.ToString("F2")} zł");
            Console.WriteLine($"    - Koszt eksploatacji wyłącznie na Pb95: {allResults.CostOnlyPb95.ToString("F2")} zł");
            Console.WriteLine();
            Console.WriteLine("Zadanie 7:");
            Console.WriteLine($"    - Korzystniejsze rozwiązanie: {allResults.BetterOption}");
        }
    }
}