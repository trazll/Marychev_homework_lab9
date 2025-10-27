namespace Task5
{
    internal class Program
    {
        static void PrintLength(string? input)
        {
            if (input == null)
            {
                Console.WriteLine("Строка отсутствует");
            }
            else
            {
                Console.WriteLine($"Длина строки: {input.Length}");
            }
        }
        static void Main(string[] args)
        {
            {
                PrintLength(null);
                PrintLength("привет");
            }
        }
    }
}
