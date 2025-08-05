using System;


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please enter your age: ");
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int age))
        {
            if (age <= 12 || age >= 65)
            {
                Console.WriteLine("Your ticket costs only GHC7");
            }
            else
            {
                Console.WriteLine("Your ticket costs GHC10");
            }
        }
        else
        {
            Console.WriteLine("Please enter a valid age as an integer.");
        }
    }
}