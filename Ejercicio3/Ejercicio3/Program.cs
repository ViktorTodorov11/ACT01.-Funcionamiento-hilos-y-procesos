using System;
using System.Threading;

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;
    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    public void Run()
    {
        long sumaParcial = 0;
        for (int i = ini; i < fin; i++)
        {
            sumaParcial += datos[i];
        }
        Resultado = sumaParcial;
    }
}

class Program
{
    static void Main()
    {
        // 1. Crear el array con valores 1..1000
        int[] datos = new int[1000];
        for (int i = 0; i < datos.Length; i++)
        {
            datos[i] = i + 1;
        }

        int numHilos = 8;
        int tamTramo = datos.Length / numHilos; // 250 elementos por hilo

        Sumador[] sumadores = new Sumador[numHilos];
        Thread[] hilos = new Thread[numHilos];

        // 2. Crear sumadores e hilos, y arrancarlos
        for (int i = 0; i < numHilos; i++)
        {
            int ini = i * tamTramo;
            int fin = (i == numHilos - 1) ? datos.Length : ini + tamTramo;

            sumadores[i] = new Sumador(datos, ini, fin);
            hilos[i] = new Thread(sumadores[i].Run);
            hilos[i].Start();
        }

        // 3. Esperar a que acaben todos los hilos
        for (int i = 0; i < numHilos; i++)
       {
            hilos[i].Join();
       }
        
        // 4. Sumar los resultados parciales
        long total = 0;
        for (int i = 0; i < numHilos; i++)
        {
            total += sumadores[i].Resultado;
        }

        Console.WriteLine($"Total: {total}"); 
    }
}