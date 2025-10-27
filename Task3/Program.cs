namespace Task3
{
    public delegate void Logger(string message);
    internal class Program
    {
        static void LogToConsole(string message)
        {
            Console.WriteLine(message);
        }
        static void Main(string[] args)
        {
            Logger logger = LogToConsole;
            logger("Привет");
        }
    }
}
