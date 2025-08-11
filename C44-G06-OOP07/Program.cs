namespace C44_G06_OOP07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Addition: " + Maths.Add(5, 3));
            Console.WriteLine("Subtraction: " + Maths.Subtract(10, 4));
            Console.WriteLine("Multiplication: " + Maths.Multiply(6, 7));
            Console.WriteLine("Division: " + Maths.Divide(15, 3));
            Console.WriteLine("Division by zero: " + Maths.Divide(15, 0));
            Console.WriteLine("Power: " + Maths.Power(2, 5));
            Console.WriteLine("Average: " + Maths.Average(new double[] { 4, 8, 12 }));

            // Show how many operations were performed
            Maths.ShowOperationCount();

            Console.ReadLine();
        }
    }
}
