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

    class Program
    {
        static Random rnd = new Random();

        public static void Main()
        {
            var devices = Enum.GetValues<Device>();
            
            var result = Enum.GetValues<TestResult>();

            for (int i = 0; i < 10; i++)
            {
                var RandomDevice = devices[rnd.Next(devices.Length)];
                var RandomResult = result[rnd.Next(result.Length)];
                var res = RandomResult;
                var dev = RandomDevice;
                Console.WriteLine($"{dev} - {res}");
            }
        }
    }
}