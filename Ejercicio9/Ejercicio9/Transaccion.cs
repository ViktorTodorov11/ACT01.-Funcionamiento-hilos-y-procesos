public class Transaccion
{
    public int Origen { get; }
    public int Destino { get; }
    public int Cantidad { get; }

    public Transaccion(int origen, int destino, int cantidad)
    {
        Origen = origen;
        Destino = destino;
        Cantidad = cantidad;
    }
}
