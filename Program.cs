using System;

namespace MethodAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate MathOperation class
            MathOperation mathOp = new MathOperation();

            // Call the method with two numbers
            mathOp.DoMath(10, 20);

            // Call the method again using named parameters
            mathOp.DoMath(x: 7, y: 14);

            Console.ReadLine();
        }
    }
}
