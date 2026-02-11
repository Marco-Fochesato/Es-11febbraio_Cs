using System;

namespace Es1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            bool x;
            do{
                Console.WriteLine("Inserisci la lunghezza del vettore:");
                x= int.TryParse(Console.ReadLine(), out n);
            } while(!x);

            int[] vett = new int[n];
            for (int i = 0; i < n; i++)
            {
                bool y;
                do{
                    Console.WriteLine("Inserisci un numero:");
                    y= int.TryParse(Console.ReadLine(), out vett[i]);
                } while(!y);
            }

            for (int j = 0; j < n; j++)
            {
                for (int k = j + 1; k < n; k++)
                {
                    if (vett[j] == vett[k])
                    {
                        Console.WriteLine("0");
                        return;
                    }
                }
            }

            Console.WriteLine("1");
        }    
    }
}
