// See https://aka.ms/new-console-template for more information
using System;



class Program
{

    static char checkGrade(int input)
{
    if (input >= 90)
    {
        return 'A';
    }
    else if (input >= 80 && input < 90)
    {
        return 'B';
    }
    else if (input >= 70 && input < 80)
    {
        return 'C';
    }
    else if (input >= 60 && input < 70)
    {
        return 'D';
    }
    else
    {
        return 'F';
    }
}

    static void Main(string[] args)
    {
        Console.WriteLine("Please enter your score: ");
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int score))
        {
            Console.WriteLine(checkGrade(score));
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid number");
        }        
    }
}

