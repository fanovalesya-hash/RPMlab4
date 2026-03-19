using System;
using System.Collections.Generic;
using System.Text;

namespace RPMlab4
{
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer Create()
        {
            return new ComputerBuilder()
                .WithCPU("AMD Ryzen 7 5800X")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 4070")
                .WithComponent("SSD NVMe 1 ТБ")
                .WithComponent("Жидкостное охлаждение")
                .WithComponent("RGB-подсветка")
                .Build();
        }
    }
}
