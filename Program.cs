using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Student Grade Calculator ===");

        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        Console.Write("Enter mark 1: ");
        double mark1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter mark 2: ");
        double mark2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter mark 3: ");
        double mark3 = Convert.ToDouble(Console.ReadLine());

        double average = (mark1 + mark2 + mark3) / 3;

        string grade;
        if (average >= 75)
            grade = "Distinction";
        else if (average >= 50)
            grade = "Pass";
        else
            grade = "Fail";

        Console.WriteLine("\nStudent: " + name);
        Console.WriteLine("Average: " + average.ToString("0.00") + "%");
        Console.WriteLine("Grade: " + grade);
    }
}
