using System;

class Program
{
    static void Main()
    {
        KodePos kp = new KodePos();

        Console.WriteLine("Daftar Kelurahan dan Kode Pos:\n");

        Console.WriteLine("Batununggal : " + kp.getKodePos("Batununggal"));
        Console.WriteLine("Kujangsari : " + kp.getKodePos("Kujangsari"));
        Console.WriteLine("Mengger : " + kp.getKodePos("Mengger"));
        Console.WriteLine("Wates : " + kp.getKodePos("Wates"));
        Console.WriteLine("Cijaura : " + kp.getKodePos("Cijaura"));
        Console.WriteLine("Jatisari : " + kp.getKodePos("Jatisari"));
        Console.WriteLine("Margasari : " + kp.getKodePos("Margasari"));
        Console.WriteLine("Sekejati : " + kp.getKodePos("Sekejati"));
        Console.WriteLine("Kebonwaru : " + kp.getKodePos("Kebonwaru"));
        Console.WriteLine("Maleer : " + kp.getKodePos("Maleer"));

        Console.WriteLine();

        DoorMachine door = new DoorMachine();
        door.BukaPintu();
        door.KunciPintu();
    }
}