
using System;
using System.Threading;

class Saludo
{
    private readonly string nombre;

    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }

    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(100);
        }
    }
}

class Program
{
    static void Main()
    {
        Saludo a = new Saludo("Ana");
        Saludo b = new Saludo("Beto");

        Thread t1 = new Thread(a.Run);
        Thread t2 = new Thread(b.Run);

        t1.Start();
        t2.Start();

        Console.WriteLine("Fin de Main");
    }
}
