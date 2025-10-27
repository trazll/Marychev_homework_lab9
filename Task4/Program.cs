namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Thermometer themp = new Thermometer();
                themp.TemperatureTooHigh += () => Console.WriteLine("Температура выше 100");
                themp.Measure(105);
                themp.Measure(95);
            }
        }
    }
}
