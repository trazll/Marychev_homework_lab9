using Newtonsoft.Json;
namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SmartLight light = new SmartLight { Brightness = 75 };
            light.OnStateChanged += (state) => Console.WriteLine(state ? "Свет включён" : "Свет выключен");
            light.Toggle();
            light.Toggle();

            string json = JsonConvert.SerializeObject(light);
            Console.WriteLine("Сериализованный JSON: " + json);

            SmartLight deserializedLight = JsonConvert.DeserializeObject<SmartLight>(json);
            if (deserializedLight != null)
            {
                Console.WriteLine($"Десериализованное состояние: IsOn={deserializedLight.IsOn}, Brightness={deserializedLight.Brightness}");
            }
        }
    }
}
