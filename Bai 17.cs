using System;

class Program
{
    static void Main()
    {
        // In de bai
        Console.WriteLine("17. Add First Character to Front and Back");

        // Nhap chuoi
        Console.Write("Nhap chuoi: ");
        string s = Console.ReadLine();

        // Lay ky tu dau tien
        char first = s[0];

        // Tao chuoi moi
        string result = first + s + first;

        // In ket qua
        Console.WriteLine("Chuoi moi: " + result);
    }
}