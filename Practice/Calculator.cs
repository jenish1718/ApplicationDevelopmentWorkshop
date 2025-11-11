using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Calculator
    {
        public Calculator(int a, int b) {
            Console.WriteLine($"The sum of {a} and {b} is: {a + b}");
            Console.WriteLine($"The subtract of {a} and {b} is: {a - b}");
            Console.WriteLine($"The product of {a} and {b} is: {a * b}");
            Console.WriteLine($"The division of {a} and {b} is: {a / b}");

        }
        public void FindOddorEven(int a)
        {
            if (a % 2 == 0)
            {
                Console.WriteLine("The number is even");
            }
            else {
                Console.WriteLine("The number is odd");
            }
        }

    }
}
