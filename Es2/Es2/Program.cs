using System;

namespace Es2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int N = 30;
            int[] a = new int[N];
            Random rnd = new Random();

            for (int i = 0; i < N; i++)
            {
                a[i] = rnd.Next(0, 101); // 0..100
            }

            Console.WriteLine("Sequenza:");
            for (int i = 0; i < N; i++)
            {
                if (i > 0) Console.Write(" ");
                Console.Write(a[i]);
            }
            Console.WriteLine();

            Console.Write("Stampa: ");
            bool firstPair = true;

            for (int i = 0; i < N; i++)
            {
                int val = a[i];
                if (val % 2 != 0) continue; // un numero che può essere doppio è pari
                int half = val / 2;

                for (int j = 0; j < N; j++)
                {
                    if (a[j] == half)
                    {
                        if (!firstPair) Console.Write(" / ");
                        Console.Write(val + " " + half);
                        firstPair = false;
                        break; // evita stampe duplicate per lo stesso valore "val"
                    }
                }
            }

            Console.WriteLine();
        }
    }
}