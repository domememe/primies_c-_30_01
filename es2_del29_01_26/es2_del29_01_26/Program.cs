using System;
using System.ComponentModel.Design;
namespace es2_29_01_26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int difficoltà = 0, n;
            Console.WriteLine("Scegli la difficoltà del gioco (1=facile, 2=medio, 3=difficile)");
            difficoltà =int.Parse(Console.ReadLine());
            while (difficoltà < 0 || difficoltà > 3)
            {
                Console.WriteLine("Scegli una difficoltà del gioco valida (1=facile, 2=medio, 3=difficile)");
                difficoltà = int.Parse(Console.ReadLine());
            }
            if (difficoltà == 1)
            {
                rnd.Next(1, 5);
                Console.WriteLine("Hai 3 tentativi, Scegli un numero da 1 a 5");
            }
            else if(difficoltà == 2){
                rnd.Next(1, 10);
                Console.WriteLine("Hai 3 tentativi, Scegli un numero da 1 a 10");
            }
            else
            {
                rnd.Next(1, 20);
                Console.WriteLine("Hai 3 tentativi, Scegli un numero da 1 a 20");
            }
            for (int i =3; i >=0; i--)
            {
                n= int.Parse(Console.ReadLine());
                if (n > difficoltà && i !=0)
                {
                    Console.WriteLine($"Numero troppo alto, hai ancora {i} tentativo/i");
                }else if( n < difficoltà && i!=0)
                {
                    Console.WriteLine($"Numero troppo basso, hai ancora {i} tentativo/i");
                }
                else if (n == difficoltà && i != 0)
                {
                    Console.WriteLine("Congratulazioni, hai vinto");
                    return;
                }
                else
                {
                    Console.WriteLine("Hai finito i tentativi");
                    return;
                } 
            }
            return;
        }
    }
}