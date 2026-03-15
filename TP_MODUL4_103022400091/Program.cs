using System;

class Program
{
    static void Main()
    {
        KodePos kp = new KodePos();

        Console.WriteLine("Kode Pos Batununggal: " + kp.getKodePos("Batununggal"));
        Console.WriteLine("Kode Pos Kujangsari: " + kp.getKodePos("Kujangsari"));
    }
}