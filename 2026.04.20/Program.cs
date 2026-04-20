using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2026._04._20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var autok = Auto.Beolvas("autok.csv");

            Console.WriteLine($"5.{autok.Count} autó található a listában");

            double atlag = autok.Average(a => a.EladottDarab);
            Console.WriteLine($"6. feladat: Az autók esetében az átlagosan eladott darabszám {atlag:F1}");

            Console.WriteLine("7. Az elmúlt 5 évben gyártott autók:");
            foreach (var auto in autok.Where(a => a.GyartasiEv >= 2019))
            {
                Console.WriteLine($"\t{auto.Marka} {auto.Modell} ({auto.GyartasiEv})");
            }

            Console.WriteLine("8. Legsikeresebb márkák listája az eladott darabszám alapján:");
            var markaCsoport = autok.GroupBy(a => a.Marka)
                                    .Select(g => new { Marka = g.Key, OsszEladas = g.Sum(a => a.EladottDarab) });
            foreach (var item in markaCsoport)
            {
                Console.WriteLine($"\t{item.Marka}: {item.OsszEladas} db");
            }
        }
    }
}