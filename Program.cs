using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введіть число: ");
        int number = int.Parse(Console.ReadLine());

        if (number % 2 == 0)
        {
            Console.WriteLine("Це парне число.");
        }
        else
        {
            Console.WriteLine("Це непарне число.");
        }
    }
}
