using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("6. Multiply Three Numbers");

        // Nhap 3 so nguyen tu ban phim
        Console.Write("Nhap a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhap b: ");
        int b = int.Parse(Console.ReadLine());
        Console.Write("Nhap c: ");
        int c = int.Parse(Console.ReadLine());

        // Tinh tich cua 3 so
        int result = a * b * c;

        // In ket qua
        Console.WriteLine($"{a} x {b} x {c} = {result}");
    }
}