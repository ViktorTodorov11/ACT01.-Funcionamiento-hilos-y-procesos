
using System;
using System.Threading;

class Program
{
    static void MostrarNumeros(int inicio, int fin, int salto)
    {
        for (int i = inicio; i <= fin; i += salto)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name}: {i}");
            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Thread pares = new Thread(() => MostrarNumeros(0, 10, 2));
        Thread impares = new Thread(() => MostrarNumeros(1, 9, 2));

        pares.Name = "pares";
        impares.Name = "impares";

        pares.Start();
        impares.Start();

        pares.Join();
        impares.Join();

        Console.WriteLine("Fin");
    }
}
