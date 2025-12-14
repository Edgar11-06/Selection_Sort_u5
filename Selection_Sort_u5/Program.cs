using System;
using Selection_Sort_u5;

namespace Selection_Sort_u5
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] datos = { 64, 25, 12, 22, 11 };

            Order.SelectionSort(datos);

            Console.WriteLine("Arreglo ordenado (Selección):");
            foreach (int n in datos)
                Console.Write(n + " ");
        }
    }
}
