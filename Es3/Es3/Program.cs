using System;

namespace Es3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float somma = 50;
            float [] numeri = new float[100];
            float num;
            int cont=0;

            for(int i=0; i<numeri.Length; i++)
            {
                bool x;
                do
                {
                    Console.WriteLine("Inserisci un numero:");
                    x= float.TryParse(Console.ReadLine(), out num);

                } while(!x);
                somma -= num;
                if(somma < 0)
                {
                    Console.WriteLine("Hai raggiunto la somma massima)");
                    break;
                }
                numeri [i]=num;
                cont++;

            }
            float primo = numeri[0];
            bool trovato = false;

            for (int i = 0; i < cont; i++)
            {
                for (int j = 0; j < cont; j++)
                {
                    if (j != i && numeri[j] != 0)
                    {
                        if (numeri[i] / numeri[j] == primo)
                        {
                            Console.WriteLine("Coppia trovata:");
                            Console.WriteLine(numeri[i] + " / " + numeri[j] + " = " + primo);
                            trovato = true;
                        }
                    }
                }
            }

            if (!trovato)
            {
                Console.WriteLine("Nessuna coppia trovata");
            }
        }
    }
}
