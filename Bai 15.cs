using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("15. Remove Character by Index");
        // Nhap chuoi va chi so
        Console.Write("Nhap chuoi: ");
        string s = Console.ReadLine();
        Console.Write("Nhap vi tri muon xoa: ");
        int i = int.Parse(Console.ReadLine());

        // Xoa ki tu tai chi so i va in ket qua
        Console.WriteLine("Ket qua sau khi xoa: " + s.Remove(i, 1));
    }
}