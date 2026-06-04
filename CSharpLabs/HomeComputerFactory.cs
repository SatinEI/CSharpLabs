using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class HomeComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("AMD Ryzen 5 5600G")
                .WithRAM(16)
                .WithGPU("Встроенная Radeon Graphics")
                .WithComponent("Wi-Fi адаптер")
                .WithComponent("Кардридер")
                .Build();
        }
    }
}
