using System;
class Program
{
	static void Main()
	{
		Console.WriteLine("1. Print Hello and Name");

		// Nhap ten tu ban phim
		Console.Write("Nhap ten cua ban: ");
		string name = Console.ReadLine();

		// In ket qua
		Console.WriteLine("Hello " + name);
	}
}
