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