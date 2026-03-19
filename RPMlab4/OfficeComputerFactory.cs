using System;
using System.Collections.Generic;
using System.Text;


namespace RPMlab4
{
    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer Create()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i5-12400")
                .WithRAM(16)
                .WithGPU("Встроенная графика")
                .WithComponent("SSD 512 ГБ")
                .WithComponent("Блок питания 400 Вт")
                .Build();
        }
    }

}
