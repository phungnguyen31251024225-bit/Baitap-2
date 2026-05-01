using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("11. Print Age Message");

        // Nhap so tuoi 
        Console.Write("Enter your age: ");
        int age = int.Parse(Console.ReadLine());

        // In ra thong bao
        Console.WriteLine("You look older than " + age);
    }
}