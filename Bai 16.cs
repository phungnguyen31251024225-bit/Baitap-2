using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("16. Swap First and Last Characters");

        // Nhap chuoi va hoan doi ky tu dau va cuoi
        Console.Write("Nhap chuoi: ");
        string s = Console.ReadLine();
        if (s.Length > 1)
            Console.WriteLine(s[s.Length - 1] + s.Substring(1, s.Length - 2) + s[0]);
    }
}