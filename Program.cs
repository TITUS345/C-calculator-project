using System;
using System.Reflection;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;

class Program
{
    static void Main()
    {
        //Calculator.Run();
        FuchThisWorld.Run();
    }

    class Calculator
    {
        public static void Run()
        {
            Console.WriteLine("Simple Calculator");
            Console.WriteLine("-----------------");

            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter operator (+, -, *, /): ");
            string op = Console.ReadLine();

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double result = 0;

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    result = num2 != 0 ? num1 / num2 : double.NaN;
                    break;
                default:
                    Console.WriteLine("Invalid operator.");
                    return;
            }

            Console.WriteLine($"Result: {result}");
        }
    }

    class FuchThisWorld
    {
        public static void Run()
        {


            try
            {
                System.Console.WriteLine("Enter your First value:");
                var fnum1 = Convert.ToDouble(Console.ReadLine());
                System.Console.WriteLine("Enter the operation(+,_,/,*)");
                string operation = Console.ReadLine();


            }
            catch (FormatException)
            {
                System.Console.WriteLine("fuckoff");
            }
            catch (Exception)
            {
                System.Console.WriteLine("Damn unepected error");
            }

        }
    }


}