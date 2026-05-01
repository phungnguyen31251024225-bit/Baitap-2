using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("20. Absolute Difference or Double It");

        // Nhap 2 so nguyen
        Console.Write("Nhap so nguyen a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhap so nguyen b: ");    
        int b = int.Parse(Console.ReadLine());

        // Tinh va in ket qua
        int d = Math.Abs(a - b);
        Console.WriteLine("Ket qua : " + (a > b ? d * 2 : d));
    }
}