using System;

public class Banco
{
    private readonly CuentaBancaria[] cuentas;
    private readonly object cerrojo = new object();

    public int Aplicadas { get; private set; }
    public int Rechazadas { get; private set; }

    public Banco(int numCuentas, int saldoInicial)
    {
        cuentas = new CuentaBancaria[numCuentas];
        for (int i = 0; i < numCuentas; i++)
            cuentas[i] = new CuentaBancaria(saldoInicial);
    }

    public void Transferir(Transaccion t)
    {
        lock (cerrojo)
        {
            if (cuentas[t.Origen].Saldo >= t.Cantidad)
            {
                cuentas[t.Origen].Reintegro(t.Cantidad);
                cuentas[t.Destino].Ingreso(t.Cantidad);
                Aplicadas++;
            }
            else
            {
                Rechazadas++;
            }
        }
    }

    public void MostrarResumen()
    {
        int sumaTotal = 0;
        for (int i = 0; i < cuentas.Length; i++)
        {
            Console.WriteLine($"Cuenta {i}: {cuentas[i].Saldo} €");
            sumaTotal += cuentas[i].Saldo;
        }
        Console.WriteLine($"Suma total: {sumaTotal} €");
        Console.WriteLine($"Aplicadas: {Aplicadas} | Rechazadas: {Rechazadas} | Total: {Aplicadas + Rechazadas}");
    }
}