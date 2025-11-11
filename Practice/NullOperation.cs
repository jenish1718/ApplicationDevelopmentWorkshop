using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class NullOperation
    {
        public void PerformNullChecks() { 
            string username = null;
            string result = username == null ? "Username not found" : "Arpan";
            string result1 = username ?? "Not Found";
            
            Console.WriteLine(result);
            Console.WriteLine(result1);
        }
    }
}
