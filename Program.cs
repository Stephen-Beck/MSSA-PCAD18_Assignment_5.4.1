/*
Write a program in C# Sharp to display the individual digits of a given number using recursion.
    Test Data :
    Input any number : 1234
    Expected Output :
        The digits in the number 1234 are : 1 2 3 4
 */

namespace Assignment_5._4._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int input;
            while (true)
            {
                Console.Write("Input a positive integer: ");
                if (int.TryParse(Console.ReadLine().Trim(),out input) && input > 0) break;
                else Console.Write("Invalid value. ");
            }
            PrintDigits(input);
        }

        static void PrintDigits(int input)
        {
            int n = input % 10;
            if (input > 0)
            {
                input /= 10;
                PrintDigits(input);
                Console.Write(n + " ");
            }
        }
    }
}
