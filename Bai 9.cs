using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("9. Average of Four Numbers");

        // Nhap 4 so
        Console.Write("Nhap so thu 1: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhap so thu 2: ");
        int b = int.Parse(Console.ReadLine());
        Console.Write("Nhap so thu 3: ");
        int c = int.Parse(Console.ReadLine());
        Console.Write("Nhap so thu 4: ");
        int d = int.Parse(Console.ReadLine());

        // Tinh trung binh cong
        double avg = (a + b + c + d) / 4.0;

        // In ket qua
        Console.WriteLine("Trung binh cong cua 4 so = " + avg);
    }
}