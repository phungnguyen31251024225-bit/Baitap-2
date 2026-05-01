using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("12. Repeat Number in Rows");

        // Nhap mot so tu ban phim
        Console.Write("Nhap so: ");
        string n = Console.ReadLine();

        // In
        Console.WriteLine($"{n} {n} {n} {n}");
        Console.WriteLine($"{n}{n}{n}{n}");
        Console.WriteLine($"{n} {n} {n} {n}");
        Console.WriteLine($"{n}{n}{n}{n}");
    }
}