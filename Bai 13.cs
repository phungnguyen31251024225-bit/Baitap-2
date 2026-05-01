using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("13. Rectangle Pattern with Number");

        // Nhap so tu ban phim
        Console.Write("Nhap mot so: ");
        string n = Console.ReadLine();

        // Ve hinh
        for (int i = 1; i <= 5; i++) // 5 hang
        {
            if (i == 1 || i == 5)
            {
                // Hang dau va hang cuoi: in full
                Console.WriteLine(n + n + n);
            }
            else
            {
                // Hang giua: in 2 ben + khoang trong o giua
                Console.WriteLine(n + " " + n);
            }
        }
    }
}