using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Temperature_Change_Event_Example
{

    public class TemperatureChangedEventArgs : EventArgs
    { 
        public double OldTemperature {  get; }
        public double NewTemperature { get; }
        public double Difference {  get; }

        public TemperatureChangedEventArgs(double oldTemperature, double newTemperature)
        {
            OldTemperature = oldTemperature;
            NewTemperature = newTemperature;
            Difference = newTemperature - oldTemperature;
        }
    }

    public class Thermostat
    {
        public event EventHandler<TemperatureChangedEventArgs> TemperatureChanged;

        private double OldTemperature;
        private double CurrentTemperature;

        public void SetTemperature(double newTemperature)
        {
            if (newTemperature != CurrentTemperature)
            {
                OldTemperature = CurrentTemperature;
                CurrentTemperature = newTemperature;
                OnTemperatureChanged(OldTemperature, CurrentTemperature);
            }
        }

        public void OnTemperatureChanged(double oldTemperature, double currentTemperature)
        {
            OnTemperatureChanged(new TemperatureChangedEventArgs(oldTemperature, currentTemperature));
        }

        public virtual void OnTemperatureChanged(TemperatureChangedEventArgs e)
        {
            TemperatureChanged?.Invoke(this, e);
        }

    }

    public class Dispalay
    {
        public void Subscribe(Thermostat thermostat)
        {
            thermostat.TemperatureChanged += HandleTemperatureChange;
        }

        public void HandleTemperatureChange(object Sender, TemperatureChangedEventArgs e)
        {
            Console.WriteLine("\n\nTemperature changed:");
            Console.WriteLine($"Temperature changed from: {e.OldTemperature}");
            Console.WriteLine($"Temperature changed to: {e.NewTemperature}");
            Console.WriteLine($"Temperature changed difference: {e.Difference}");

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Thermostat thermostat = new Thermostat();
            Dispalay dispalay = new Dispalay();

            dispalay.Subscribe(thermostat);

            thermostat.SetTemperature(20);

            thermostat.SetTemperature(30);

            thermostat.SetTemperature(30);
        }
    }
}
