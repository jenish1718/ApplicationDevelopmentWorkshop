namespace Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Calculator cl =new Calculator(10,20);
            cl.FindOddorEven(2);
            NullOperation nl = new NullOperation();
            nl.PerformNullChecks();
            Loops loops = new Loops();
            loops.Sumofnumber();
            ExceptionHandeling eh = new ExceptionHandeling();
            eh.CheckNumber();


        }
    }
}