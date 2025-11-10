namespace Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Arpan";
            int num = 42;
            //double pi = 3.14;
            byte age = 21;
            bool isMale = true;
            char grade = 'A';
            // Console.WriteLine($"Hello {name}! Your lucky number is {luckyNumber}. Pi is approximately {pi}. You are {age} years your grade is {grade}");
            string str = num.ToString();
            string pi = "3.14";
            double pie = Convert.ToDouble(pi);
            Console.WriteLine(pie);


            // Arrays
            int[] number = { 1,  2, 3, 4, 5 };
            Console.WriteLine(number[1]);


            //Console.WriteLine(str);

            //Console.WriteLine($"Hello {name}! Your lucky number is {luckyNumber} ");
        }
        //static void Constant()
        //{
        //    const double pi = 3.14;


        //}
    }
}
