using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("19. Sum or Triple Sum of Integers");

        // Nhap 2 so nguyen
        Console.Write("Nhap so nguyen thu nhat: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhap so nguyen thu hai: ");
        int b = int.Parse(Console.ReadLine());

        // Neu 2 so bang nhau thi lay gap 3 tong
        if (a == b)
        {
            int result = (a + b) * 3;
            Console.WriteLine("Ket qua = " + result);
        }
        else
        {
            // Neu khac nhau thi chi tinh tong
            int result = a + b;
            Console.WriteLine("Ket qua = " + result);
        }
    }
}