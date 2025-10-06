using System;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!"); 

namespace TesterGooglePixela.SpasitePJ
{
    enum Device
    {
        ComputerCoreUltra9_299,
        iPhone27,
        iPad27,
        AppleTV27,
        HomePod27,
        SasungS90,
        Xiaomi99SuperUltraProMaxPlusJ7500MegaPixels,
        GooglePixelProXL,
        GooglePixel13,
        PocoX3ProC4Edition,
        Printer,
        Camera,
        Router,
        Scanner
    }
    enum TestResult
    {
        Passed,
        Failed,
        Error,
        Detonated
    }
    
    public class Devices
    {
        public string Name { get; set; }
        public string IsWorking { get; protected set; }

        public Devices(string name, string work)
        {
            Name = name;
            IsWorking = work;
        }

        public override string ToString()
        {
            return $"{Name} (Статус: {IsWorking})";
        }
    }

    class Program
    {
        static Random rnd = new Random();
        private static List<Devices> deviceslist = new List<Devices>();
        public static void Main()
        {
            var devices = Enum.GetValues<Device>();
            
            var result = Enum.GetValues<TestResult>();

            foreach (var p in Enum.GetValues(typeof(Device)))
            {
                var RandomResult = result[rnd.Next(result.Length)];
                string res = RandomResult.ToString();
                deviceslist.Add(new Devices(p.ToString(), res));
            }

            foreach (var d in deviceslist)
            {
                Console.WriteLine(d.Name + " - " + d.IsWorking);
            }
        }
    }
}