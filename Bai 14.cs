using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("14. Celsius to Kelvin and Fahrenheit");

        // Nhap do C 
        Console.Write("Nhap do C: ");
        int c = int.Parse(Console.ReadLine());

        // Tinh do K, F va in
        Console.WriteLine("Kelvin = " + (c + 273));
        Console.WriteLine("Fahrenheit = " + (c * 18 / 10 + 32));
    }
}