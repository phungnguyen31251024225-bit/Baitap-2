using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("2. Sum of Two Numbers");

        // Nhap a va b
        Console.Write("Nhap a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhap b: ");
        int b = int.Parse(Console.ReadLine());

        // Tinh tong
        int sum = a + b;

        // In ket qua
        Console.WriteLine("Tong a + b = " + sum);
    }
}