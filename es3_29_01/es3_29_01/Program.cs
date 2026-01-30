using System;

namespace es_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a, b;
            int n, m, risultato = 1, y = 0, z = 0, w, k;

            Console.WriteLine("Quanti pezzi ci sono nel primo caso");
            bool e = int.TryParse(Console.ReadLine(), out n);
            while (!e)
            {
                Console.WriteLine("Errore, quanti pezzi ci sono nel primo caso");
                e = int.TryParse(Console.ReadLine(), out n);
            }
            a = new int[n];
            w = n; 

            Console.WriteLine("Quanti pezzi ci sono nel secondo caso");
            bool t = int.TryParse(Console.ReadLine(), out m);
            while (!t)
            {
                Console.WriteLine("Errore, quanti pezzi ci sono nel secondo caso");
                t = int.TryParse(Console.ReadLine(), out m);
            }
            b = new int[m];
            k = m; 

            int tempN = n; 
            int tempM = m; 
            
            for (int i = 2; i <= tempN; i++)
            {
                while (tempN % i == 0)
                {
                    a[y] = i;
                    y++;
                    tempN /= i;
                }
            }

            
            for (int i = 2; i <= tempM; i++)
            {
                while (tempM % i == 0)
                {
                    b[z] = i;
                    z++;
                    tempM /= i;
                }
            }

            
            int i1 = 0, i2 = 0;
            while (i1 < y && i2 < z) 
            {
                if (a[i1] == b[i2])
                {
                    risultato *= a[i1];
                    i1++;
                    i2++;
                }
                else if (a[i1] < b[i2])
                {
                    i1++;
                }
                else
                {
                    i2++;
                }
            }

            Console.WriteLine($"I pezzi possono essere divisi in {risultato}");
        }
    }
}
