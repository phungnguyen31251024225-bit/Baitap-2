using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("7. Arithmetic Operations");

        // Nhap 2 so nguyen tu ban phim
        Console.Write("Nhap a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhap b: ");
        int b = int.Parse(Console.ReadLine());

        // Thuc hien cac phep toan va in ket qua
        Console.WriteLine($"{a} + {b} = {a + b}");
        Console.WriteLine($"{a} - {b} = {a - b}");
        Console.WriteLine($"{a} x {b} = {a * b}");
        Console.WriteLine($"{a} / {b} = {a / b}");
        Console.WriteLine($"{a} mod {b} = {a % b}");
    }
}
