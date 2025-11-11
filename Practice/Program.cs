namespace Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {


            // Week 02 - Data Types and Variables

            //    string name = "Arpan";
            //    int num = 42;
            //    //double pi = 3.14;
            //    byte age = 21;
            //    bool isMale = true;
            //    char grade = 'A';
            //    // Console.WriteLine($"Hello {name}! Your lucky number is {luckyNumber}. Pi is approximately {pi}. You are {age} years your grade is {grade}");
            //    string str = num.ToString();
            //    string pi = "3.14";
            //    double pie = Convert.ToDouble(pi);
            //    Console.WriteLine(pie);


            //    // Arrays
            //    int[] number = { 1,  2, 3, 4, 5 };
            //    Console.WriteLine(number[1]);


            //    //Console.WriteLine(str);

            //    //Console.WriteLine($"Hello {name}! Your lucky number is {luckyNumber} ");
            //}
            ////static void Constant()
            ////{
            ////    const double pi = 3.14;


            ////}
            ///

            // Week 03 - Control Flow, Operators, and Error Handeling

            // Arthematic Operators
            //int a = 10, b = 20;
            //Console.WriteLine($"The sum of {a} and {b} is: {a + b}");


            //int num1 = 15, num2 = 4;
            //string result = num1 == num2 ? "Both numbers are equal":
            //    num1 > num2 ? "num1 is greater than num2" : "num2 is greater than num1";
            //Console.WriteLine(result);


            //// Foreach loop
            //string[] animals = { "Cat", "Mouse", "Dog", "Lion", "Tiger" };
            //foreach (string animal in animals)
            //{
            //    Console.WriteLine(animal);
            //}

            //    List<double> prices = new List<double>() { 10.99, 12.32, 13.66, 19.99 };
            //    double total = 0;
            //    foreach (double price in prices)
            //    {
            //        Console.WriteLine(price);
            //        total += price;


            //    }
            //    Console.WriteLine($"The total Price is: {total}");



            Calculator cl =new Calculator(10,20);
            cl.FindOddorEven(2);
            NullOperation nl = new NullOperation();
            nl.PerformNullChecks();


        }
    }
}