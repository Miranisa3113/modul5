using System;
using System.Collections.Generic;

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

class SimpleDataBase<T>
{
    private List<T> storedData;
    private List<DateTime> inputDates;

    public SimpleDataBase()
    {
        storedData = new List<T>();
        inputDates = new List<DateTime>();
    }

    public void AddNewData(T data)
    {
        storedData.Add(data);
        inputDates.Add(DateTime.Now);
    }

    public void PrintAllData()
    {
        for (int i = 0; i < storedData.Count; i++)
        {
            Console.WriteLine($"Data {i + 1} berisi: {storedData[i]}, yang disimpan pada waktu UTC: {inputDates[i]} AM");
        }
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

        Console.WriteLine(); 

        
        SimpleDataBase<float> db = new SimpleDataBase<float>();

        db.AddNewData(a);
        db.AddNewData(b);
        db.AddNewData(c);

        db.PrintAllData();
    }
}