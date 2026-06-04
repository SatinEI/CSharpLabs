using ConsoleApp5;

namespace CSharpLabs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Конфигурация вручную через ComputerBuilder:");
            Computer customPC = new ComputerBuilder()
                .WithCPU("AMD Ryzen 7 5800X")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 3080")
                .WithComponent("SSD 1TB")
                .WithComponent("HDD 2TB")
                .Build();
            customPC.Display();

            Console.WriteLine("\nОфисная конфигурация");
            IComputerFactory officeFactory = new OfficeComputerFactory();
            Computer officePC = officeFactory.Construct();
            officePC.Display();

            Console.WriteLine("Игровая конфигураци");
            Computer gamingPC = new GamingComputerFactory().Construct();
            gamingPC.Display();


            Computer homePrototype = new HomeComputerFactory().Construct();
            Console.WriteLine("домашний ПК:");
            homePrototype.Display();

            Computer shallowCopy = homePrototype.ShallowCopy();
            Computer deepCopy = homePrototype.DeepCopy();

            shallowCopy.AdditionalComponents.Add("USB-хаб (shallow)");
            deepCopy.AdditionalComponents.Add("Монитор (deep)");

            Console.WriteLine("\nОригинал");
            homePrototype.Display();
            Console.WriteLine("shallowCopy");
            shallowCopy.Display();
            Console.WriteLine("deepCopy");
            deepCopy.Display();



            PrototypeRegistry registry1 = PrototypeRegistry.Instance;
            PrototypeRegistry registry2 = PrototypeRegistry.Instance;

            Console.WriteLine($"{ReferenceEquals(registry1, registry2)}");

            Computer gamingFromRegistry = registry1.GetPrototype("gaming");
            gamingFromRegistry.AdditionalComponents.Add("Геймпад");
            gamingFromRegistry.Display();

            Console.WriteLine("Оригинал");
            Computer originalGaming = registry1.GetPrototype("gaming");
            originalGaming.Display();



            Console.ReadKey();
        }
    }
}
