using System;

public class TriangleAreaCalculator
{
    public static double CalculateArea(double triangleBase, double height)
    {
        if (triangleBase <= 0 || height <= 0)
        {
            throw new ArgumentException("Base and height must be positive values.");
        }
        return 0.5 * triangleBase * height;
    }

    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the base of the triangle:");
        string baseInput = Console.ReadLine();
        double triangleBase;

        while (!double.TryParse(baseInput, out triangleBase) || triangleBase <= 0)
        {
            Console.WriteLine("Invalid input. Please enter a positive number for the base:");
            baseInput = Console.ReadLine();
        }

        Console.WriteLine("Enter the height of the triangle:");
        string heightInput = Console.ReadLine();
        double height;

        while (!double.TryParse(heightInput, out height) || height <= 0)
        {
            Console.WriteLine("Invalid input. Please enter a positive number for the height:");
            heightInput = Console.ReadLine();
        }

        try
        {
            double area = CalculateArea(triangleBase, height);
            Console.WriteLine($"The area of the triangle is: {area}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
