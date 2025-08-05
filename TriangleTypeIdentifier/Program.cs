using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the dimensions of the triangle one by one and in integer form");
        Console.WriteLine("Enter the first side: ");
        string side1 = Console.ReadLine();
        Console.WriteLine("Enter the second side: ");
        string side2 = Console.ReadLine();
        Console.WriteLine("Enter the final side of the triangle: ");
        string side3 = Console.ReadLine();
        {
            if (side1 == side2 && side1 == side3)
            {
                Console.WriteLine("It is an equilateral triangle");
            }
            else if ((side1 == side2 && side1 != side3) || (side2 == side3 && side2 != side1))
            {
                Console.WriteLine("It is an isosceles triangle");
            }
            else
            {
                Console.WriteLine("It is a scalene triangle");
            }
        }
    }
}