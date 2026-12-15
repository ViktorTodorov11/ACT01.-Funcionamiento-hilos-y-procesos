using System;

public class Lector
{
    private readonly BufferTransacciones buffer;
    private readonly int numTransferencias;
    private readonly int numCuentas;
    private readonly int numTrabajadores;

    public Lector(BufferTransacciones buffer, int numTransferencias, int numCuentas, int numTrabajadores)
    {
        this.buffer = buffer;
        this.numTransferencias = numTransferencias;
        this.numCuentas = numCuentas;
        this.numTrabajadores = numTrabajadores;
    }

    public void Run()
    {
        Random rnd = new Random();
        for (int i = 0; i < numTransferencias; i++)
        {
            int origen = rnd.Next(numCuentas);
            int destino;
            do
            {
                destino = rnd.Next(numCuentas);
            } while (destino == origen);

            int cantidad = rnd.Next(1, 601);
            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
        }

        // Enviamos un null (marca de fin) por cada trabajador
        for (int i = 0; i < numTrabajadores; i++)
        {
            buffer.Almacenar(null);
        }
    }
}
