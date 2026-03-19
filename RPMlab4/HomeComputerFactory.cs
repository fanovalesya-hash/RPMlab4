using System;
using System.Collections.Generic;
using System.Text;

namespace RPMlab4
{
    public class HomeComputerFactory : IComputerFactory
    {
        public Computer Create()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i7-12700")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 3060")
                .WithComponent("SSD 1 ТБ + HDD 2 ТБ")
                .WithComponent("Wi-Fi 6 адаптер")
                .WithComponent("Блок питания 650 Вт")
                .Build();
        }
    }
}
