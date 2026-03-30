using System;

class Penjumlahan
{
    public T JumlahTigaAngka<T>(T a, T b, T c)
    {
        dynamic x = a;
        dynamic y = b;
        dynamic z = c;
        return x + y + z;
    }
}

class Program
{
    static void Main()
    {
        Penjumlahan p = new Penjumlahan();

        float a = 10;
        float b = 30;
        float c = 82;

        var hasil = p.JumlahTigaAngka(a, b, c);

        Console.WriteLine("Hasil: " + hasil);
    }
}