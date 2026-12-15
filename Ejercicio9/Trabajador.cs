public class Trabajador
{
    private readonly BufferTransacciones buffer;
    private readonly Banco banco;

    public Trabajador(BufferTransacciones buffer, Banco banco)
    {
        this.buffer = buffer;
        this.banco = banco;
    }

    public void Run()
    {
        while (true)
        {
            Transaccion t = buffer.Extraer();
            if (t == null) // Si saca la marca de fin, termina
                break;

            banco.Transferir(t);
        }
    }
}
