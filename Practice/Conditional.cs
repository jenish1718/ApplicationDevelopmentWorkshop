using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Conditional
    {
        public void CheckAge()
        {
            Console.WriteLine("Please Enter your age:\n");
            int age = int.Parse(Console.ReadLine());
            if (age<13)
            {
                Console.WriteLine("You are Young");
                
            }
            else if(age > 13 && age < 19){
                Console.WriteLine("You are a teenager");
            }
            else
            {
                Console.WriteLine("You are an adult");
            }
        }
    }
}
