using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("5. Swap Two Numbers");

        //Nhap a va b
        Console.Write("Nhap a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhap b: ");
        int b = int.Parse(Console.ReadLine());

        // Hoan doi hai so
        int temp = a;
        a = b;
        b = temp;

        // Hien thi ket qua
        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);
    }
}
