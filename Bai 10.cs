using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("10. Specified Formula with Three Numbers");

        // Nhap 3 so nguyen tu ban phim
        Console.WriteLine("Nhap 3 so nguyen:");
        Console.Write("Nhap x: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("Nhap y: ");
        int y = int.Parse(Console.ReadLine());
        Console.Write("Nhap z: ");
        int z = int.Parse(Console.ReadLine());

        // Tinh toan va in ra ket qua cua bieu thuc
        Console.WriteLine("(x + y) * z = " + ((x + y) * z));
        Console.WriteLine("(x * y) + (y * z) = " + (x * y + y * z));
    }
}
