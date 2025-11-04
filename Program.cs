using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введіть число: ");
        int number = int.Parse(Console.ReadLine());

        if (number == 0)
        {
            Console.WriteLine("Це нуль.");
        }
        else
        {
            if (number % 2 == 0)
                Console.Write("Це парне ");
            else
                Console.Write("Це непарне ");

            if (number > 0)
                Console.WriteLine("додатне число.");
            else
                Console.WriteLine("від’ємне число.");
        }
    }
}
