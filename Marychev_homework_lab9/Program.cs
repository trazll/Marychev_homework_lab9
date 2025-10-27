using MathLibrary;

namespace Marychev_homework_lab9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathTools val = new MathTools();
            Console.WriteLine($"Сумма: {val.Add(1, 2)}");
            Console.WriteLine($"Произведение: {val.Multiply(2, 2)}");
        }
    }
}

