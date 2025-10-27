using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    public class Thermometer
    {
        public event Action TemperatureTooHigh;
        public void Measure(int value)
        {
            if (value > 100)
            {
                TemperatureTooHigh?.Invoke();
            }
        }
    }
}
