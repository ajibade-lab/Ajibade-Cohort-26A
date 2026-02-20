using System;

namespace Ajibade_Cohort_26A
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ARITHMETIC OPERATOR ASSIGNMENT\n");

            // 1. Create and Input 5 int values 
            Console.Write("Enter 1st Number: ");
            int n1 = int.Parse(Console.ReadLine());

            Console.Write("Enter 2nd Number: ");
            int n2 = int.Parse(Console.ReadLine());

            Console.Write("Enter 3rd Number: ");
            int n3 = int.Parse(Console.ReadLine());

            Console.Write("Enter 4th Number: ");
            int n4 = int.Parse(Console.ReadLine());

            Console.Write("Enter 5th Number: ");
            int n5 = int.Parse(Console.ReadLine());

            Console.WriteLine("\nResults");

            // 2. Perform Addition (+)
            int sum = n1 + n2 + n3 + n4 + n5;
            Console.WriteLine($"Addition(sum): {sum}");

            // 3. Perform Subtraction (-)
            int diff = n1 - n2 - n3 - n4 - n5;
            Console.WriteLine($"Subtraction(difference): {diff}");

            // 4. Perform Multiplication (*)
            long product = (long)n1 * n2 * n3 * n4 * n5;
            Console.WriteLine($"Multiplication(product): {product}");

            // 5. Perform Division (/)
            double division = (double)n1 / n2;
            Console.WriteLine($"Division(n1/n2): {division}");

            // 6. Perform Modulus (%)
            int remainder = (int)n1 % n2;
            Console.WriteLine($"Modulus(% of n1/n2): {remainder}");

            Console.WriteLine("\nPress any key to exit...");
            Console.Read();

        }
    }
}