using System;

namespace esValoriPrimi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 0, contatore = 0;
            Console.WriteLine("Inserisci un numero");
            bool x = int.TryParse(Console.ReadLine(), out n);

            while (!x)
            {
                Console.WriteLine("Inserisci un numero bono");
                x = int.TryParse(Console.ReadLine(), out n);
            }
            while (n < 1)
            {
                Console.WriteLine("Inserisci un numero positivo");
                x = int.TryParse(Console.ReadLine(), out n);
                }
            for (int i = 2; i <= n; i++) 
            {
                contatore = 0;

                for (int r = 1; r <= i; r++)
                {
                    if (i % r == 0)
                    {
                        contatore++;
                    }
                }

                if (contatore == 2)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}

