using System;

namespace es_4_30_01_26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n, e, monete=0;
            double tot = 0, c;
            bool b;
            while (tot < 5)
            {
                Console.WriteLine("Premi 1 se vuoi donare euro, Premi 2 se vuoi donare centesimi");
                b = int.TryParse(Console.ReadLine(), out n);
                while (!b || (n != 1 && n != 2))
                {
                    Console.WriteLine("Errore. Premi 1 (euro) o 2 (centesimi)");
                    b = int.TryParse(Console.ReadLine(), out n);
                }
                if (n == 1)
                {
                    Console.WriteLine("Inserisci moneta in euro (1, 2 o 5)");
                    b = int.TryParse(Console.ReadLine(), out e);

                    while (!b || e < 0 || (e != 1 && e != 2 && e != 5))
                    {
                        Console.WriteLine("Errore. Inserisci 1, 2 o 5");
                        b = int.TryParse(Console.ReadLine(), out e);
                    }

                    tot += e;
                    monete++;
                }
                else
                {
                    Console.WriteLine("Inserisci centesimi (1,2,5,10,20,50)");
                    b = double.TryParse(Console.ReadLine(), out c);

                    while (!b || c < 0 ||
                        (c != 1 && c != 2 && c != 5 && c != 10 && c != 20 && c != 50))
                    {
                        Console.WriteLine("Errore. Inserisci 1,2,5,10,20 o 50");
                        b = double.TryParse(Console.ReadLine(), out c);
                    }

                    tot += c * 0.01;
                    monete++;
                }

                Console.WriteLine($"Totale donato: {tot} €");
            }

            Console.WriteLine($"Grazie per la donazione!Hai dato in tutto {monete} monete");
        }
    }
}