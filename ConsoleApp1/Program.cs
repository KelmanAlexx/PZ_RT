using System;

namespace TesterGooglePixela.SpasitePJ
{
    interface ITestable
    {
        void Test();
    }
    abstract class Device : ITestable
    {
        public string Name { get; set; }
        public bool IsWorking { get; set; }

        public Device(string name)
        {
            Name = name;
            IsWorking = true;
        }
        
        public abstract void Test();

    }
    
    class Computer : Device
    {
        public Computer(string name) : base(name) { }

        public override void Test()
        {
            Console.WriteLine("---");
            Console.WriteLine($"Тестирую компьютер: {Name}");
            if (new Random().Next(0, 5) == 0)
            {
                throw new Exception("ВИДЮХА СГОРЕЛА БЛЯЯЯЯЯЯ!");
            }
            Console.WriteLine("Компьютер с кайфом запускает танки.");
        }
    }
    
    class Phone : Device
    {
        public Phone(string name) : base(name) { }

        public override void Test()
        {
            Console.WriteLine("---");
            Console.WriteLine($"Тестирую смартфон: {Name}");
            if (new Random().Next(0, 5) == 1)
            {
                throw new Exception("Смартфон сдетонировал!");
            }
            Console.WriteLine("Телефон запускает бравл старс.");
        }
    }
    
    class Camera : Device
    {
        public Camera(string name) : base(name) { }

        public override void Test()
        {
            Console.WriteLine("---");
            Console.WriteLine($"Тестирую камеру: {Name}");
            if (new Random().Next(0, 5) == 2)
            {
                throw new Exception("Кто-то украл линзу.");
            }
            Console.WriteLine("Камера снимает и ладно.");
        }
    }
    
    class Scanner : Device
    {
        public Scanner(string name) : base(name) { }

        public override void Test()
        {
            Console.WriteLine("---");
            Console.WriteLine($"Тестирую сканер: {Name}");
            if (new Random().Next(0, 5) == 3)
            {
                throw new Exception("Сканер выдаёт HTTP ошибку 418.");
            }
            Console.WriteLine("Сканер на чилле на расслабоне.");
        }
    }
    
    class Program
    {
        static Random rnd = new Random();
        static List<Device> devices = new List<Device>()
        {
            new Computer("I5-14900KF Turbo-Boost+, GT 1030, 2GB RAM, Aerocool KSAS 200W"),
            new Computer("Threadripper x99, RTX 5090TI, 128GB RAM, Aerocool KSAS 1000W"),
            new Phone("Poco X6 Pro Max Plus x Minecraft Pocrt Edition 1.7.2 edition pro max 199mp"),
            new Phone("iPhone 27 Pro Max Air Plus"),
            new Camera("Canon x300 GTS"),
            new Scanner("Сканер в офисе Трампа")
        };
        public static void Main()
        {
            foreach (var device in devices)
            {
                try
                {
                    device.Test();
                }
                catch (Exception ex)
                {
                    device.IsWorking = false;
                    Console.WriteLine($"Ошибка при тесте {device.Name}: {ex.Message}");
                }
            }
            Console.WriteLine("---");
        }
    }
}