using System.Threading;

class Program
{
    static void Main()
    {
        const int NUM_CUENTAS = 5;
        const int SALDO_INICIAL = 1000;
        const int TAM_BUFFER = 10;
        const int NUM_TRANSFERENCIAS = 200;
        const int NUM_TRABAJADORES = 3;

        Banco banco = new Banco(NUM_CUENTAS, SALDO_INICIAL);
        BufferTransacciones buffer = new BufferTransacciones(TAM_BUFFER);

        Lector lector = new Lector(buffer, NUM_TRANSFERENCIAS, NUM_CUENTAS, NUM_TRABAJADORES);
        Thread hiloLector = new Thread(lector.Run);

        Thread[] hilosTrabajadores = new Thread[NUM_TRABAJADORES];
        for (int i = 0; i < NUM_TRABAJADORES; i++)
        {
            Trabajador trabajador = new Trabajador(buffer, banco);
            hilosTrabajadores[i] = new Thread(trabajador.Run);
        }

        hiloLector.Start();
        foreach (Thread h in hilosTrabajadores)
            h.Start();

        hiloLector.Join();
        foreach (Thread h in hilosTrabajadores)
            h.Join();

        banco.MostrarResumen();
    }
}