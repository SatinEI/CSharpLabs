using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i3-12100")
                .WithRAM(8)
                .WithGPU("Встроенная Intel UHD 730")
                .WithComponent("Клавиатура")
                .WithComponent("Мышь")
                .Build();
        }
    }
}
