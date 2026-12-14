class Cola
{
    private readonly int[] datos;
    private int sigEnt, sigSal, ocupados;
    private readonly object cerrojo = new object();

    public Cola(int tam)
    {
        datos = new int[tam];
    }

    public void Almacenar(int x)
    {
        lock (cerrojo)
        {
            while (ocupados == datos.Length)
                Monitor.Wait(cerrojo);
            datos[sigEnt] = x;
            sigEnt = (sigEnt + 1) % datos.Length;
            ocupados++;
            Monitor.PulseAll(cerrojo); // (1)
        }
    }

    public int Extraer()
    {
        lock (cerrojo)
        {
            while (ocupados == 0) // (2)
                Monitor.Wait(cerrojo);
            int x = datos[sigSal];
            sigSal = (sigSal + 1) % datos.Length; // (3)
            ocupados--; // (4)
            Monitor.PulseAll(cerrojo);
            return x;
        }
    }
}
