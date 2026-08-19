using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigniment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            double num1;

            if (!double.TryParse(Console.ReadLine(), out num1))
            {
                Console.WriteLine("Invalid number!");
                return;
            }

            Console.Write("Enter second number: ");
            double num2;

            if (!double.TryParse(Console.ReadLine(), out num2))
            {
                Console.WriteLine("Invalid number!");
                return;
            }


            Console.Write("Enter operation (+, -, *, /): ");
            string operation = Console.ReadLine();

            double result;


            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    Console.WriteLine("Result = " + result);
                    break;

                case "-":
                    result = num1 - num2;
                    Console.WriteLine("Result = " + result);
                    break;

                case "*":
                    result = num1 * num2;
                    Console.WriteLine("Result = " + result);
                    break;

                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Cannot divide by zero!");
                    }
                    else
                    {
                        result = num1 / num2;
                        Console.WriteLine("Result = " + result);
                    }
                    break;

                default:
                    Console.WriteLine("Invalid operation!");
                    break;
            }
        }
    }
}
