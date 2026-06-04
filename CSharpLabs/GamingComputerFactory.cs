using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i9-13900K")
                .WithRAM(32)
                .WithGPU("NVIDIA GeForce RTX 4090")
                .WithComponent("Игровая клавиатура")
                .WithComponent("Игровая мышь")
                .WithComponent("Водяное охлаждение")
                .Build();
        }
    }
}
