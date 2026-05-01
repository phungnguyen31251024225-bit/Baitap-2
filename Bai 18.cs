using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("18. Check Positive and Negative Pair");

        // Nhap 2 so nguyen
        Console.Write("Nhap so nguyen a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhap so nguyen b: ");
        int b = int.Parse(Console.ReadLine());

        // Kiem tra xem co phai la cap so doi am duong hay khong
        Console.WriteLine((a < 0 && b > 0) || (a > 0 && b < 0));
    }
}