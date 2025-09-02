using System;
namespace OverloadingExample
{
    public class program
    {
        static void Main (string[] args)
        {
            Console.WriteLine("Please choose the following Math operation");
            Console.WriteLine("1.Addition (int, int)");
            Console.WriteLine("2.Addition (decimal, decimal, decimal)");
            Console.WriteLine("3.Multipication (float, float)");
            Console.WriteLine("4.Multipication (float, float, float)");
            Console.WriteLine("Enter your choice (1-4):");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter two integers: ");
                    int a = int.Parse(Console.ReadLine());
                    int b = int.Parse(Console.ReadLine());
                    Console.WriteLine($"Result: {Maths.Add(a, b)}");
                    break;

                case 2:
                    Console.Write("Enter three decimals: ");
                    decimal d1 = decimal.Parse(Console.ReadLine());
                    decimal d2 = decimal.Parse(Console.ReadLine());
                    decimal d3 = decimal.Parse(Console.ReadLine());
                    Console.WriteLine($"Result: {Maths.Add(d1, d2, d3)}");
                    break;

                case 3:
                    Console.Write("Enter two floats: ");
                    float f1 = float.Parse(Console.ReadLine());
                    float f2 = float.Parse(Console.ReadLine());
                    Console.WriteLine($"Result: {Maths.Multiply(f1, f2)}");
                    break;

                case 4:
                    Console.Write("Enter three floats: ");
                    float g1 = float.Parse(Console.ReadLine());
                    float g2 = float.Parse(Console.ReadLine());
                    float g3 = float.Parse(Console.ReadLine());
                    Console.WriteLine($"Result: {Maths.Multiply(g1, g2, g3)}");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}
