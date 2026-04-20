using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2026._04._20
{
    class Auto
    {
            public int Sorszam { get; set; }
            public string Marka { get; set; }
            public string Modell { get; set; }
            public int GyartasiEv { get; set; }
            public string Szin { get; set; }
            public int EladottDarab { get; set; }
            public int AtlagAr { get; set; }

            public Auto(string sor)
            {
                var adatok = sor.Split(';');

                Sorszam = int.Parse(adatok[0]);
                Marka = adatok[1];
                Modell = adatok[2];
                GyartasiEv = int.Parse(adatok[3]);
                Szin = adatok[4];
                EladottDarab = int.Parse(adatok[5]);
                AtlagAr = int.Parse(adatok[6]);
            }

            public static List<Auto> Beolvas(string fajlnev)
            {
                var lista = new List<Auto>();
                var sorok = File.ReadAllLines(fajlnev);

                for (int i = 1; i < sorok.Length; i++)
                {
                    lista.Add(new Auto(sorok[i]));
                }

                return lista;
            }
        }
    }
