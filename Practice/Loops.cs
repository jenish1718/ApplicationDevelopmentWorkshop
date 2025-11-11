using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Loops
    {
        public void Sumofnumber()
        {
            Console.WriteLine("Enter a number n");
            int n = int.Parse(Console.ReadLine());
            int x = 0;
            for (int i=0; i<=n; i++)
            {
                x += i; 
            }
            Console.WriteLine("The sum is:", x);
        }
    }
}
