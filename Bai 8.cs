using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("8. Multiplication Table");

        // Nhap so nguyen duong n
        Console.Write("Nhap so ma ban muon tinh bang cuu chuong: ");
        int n = int.Parse(Console.ReadLine());

        // In bang cuu chuong n
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{n} * {i} = {n * i}");
        }
    }
}
