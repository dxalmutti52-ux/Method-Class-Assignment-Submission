using System;

namespace MethodAssignment
{
    class MathOperation
    {
        // Create a void method that takes two integers as parameters
        // Perform a math operation on the first integer and display the second integer
        public void DoMath(int x, int y)
        {
            // Perform a math operation on the first integer
            int result = x + 5;

            // Display the second integer
            Console.WriteLine("Second number: " + y);

            // Display the result of the math operation
            Console.WriteLine("First number + 5 = " + result);
        }
    }
}
