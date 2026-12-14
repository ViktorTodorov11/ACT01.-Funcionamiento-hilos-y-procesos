using System;
using System.Threading;

class Cuenta
{
    private int saldo;
    private readonly object cerrojo = new object();

    public Cuenta(int inicial) { saldo = inicial; }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine($"[+] Ingresados {cantidad}€. Saldo actual: {saldo}€");
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            while (saldo < cantidad)
            {
                Console.WriteLine($"[!] Saldo insuficiente ({saldo}€) para retirar {cantidad}€. Esperando...");
                Monitor.Wait(cerrojo);
            }
            saldo -= cantidad;
            Console.WriteLine($"[-] Retirados {cantidad}€. Saldo final: {saldo}€");
        }
    }
}

class Ej6B
{
    static void Main()
    {
        Cuenta c = new Cuenta(0);

        Thread tRetirar = new Thread(() => c.Retirar(50));
        Thread tIngresar = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(100);
                c.Ingresar(10);
            }
        });

        tRetirar.Start();
        tIngresar.Start();

        tRetirar.Join();
        tIngresar.Join();
    }
}