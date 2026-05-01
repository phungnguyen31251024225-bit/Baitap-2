using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("3. Divide Two Numbers");

        //Nhập a va b 
        Console.Write("Nhap a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhap b: ");
        int b = int.Parse(Console.ReadLine());

        //Chia
        int result = a / b;

        //In ket qua
        Console.WriteLine("Ket qua a chia b = " + result);
    }
}
