using System;

namespace DeviceMonitor
{
    class TemperatureModule
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Temperature Module Running...");

            VibrationModule.RunVibrationModule();
        }
    }

    class VibrationModule
    {
        public static void RunVibrationModule()
        {
            Console.WriteLine("Vibration Module Running...");
        }
    }
}
