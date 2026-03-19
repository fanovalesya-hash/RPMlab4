using RPMlab4;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var officePC = new ComputerBuilder()
            .WithCPU("Intel Core i5-12400")
            .WithRAM(16)
            .WithGPU("Встроенная графика")
            .WithComponent("SSD 512 ГБ")
            .WithComponent("Блок питания 400 Вт")
            .Build();

        Console.WriteLine("Офисный ПК (создан через Builder):");
        officePC.Display();

        var gamingPC = new ComputerBuilder()
            .WithCPU("AMD Ryzen 7 5800X")
            .WithRAM(32)
            .WithGPU("NVIDIA RTX 4070")
            .WithComponent("SSD NVMe 1 ТБ")
            .WithComponent("Жидкостное охлаждение")
            .WithComponent("RGB-подсветка")
            .Build();

        Console.WriteLine("Игровой ПК (создан через Builder):");
        gamingPC.Display();

        Computer original = new ComputerBuilder()
            .WithCPU("AMD Ryzen 5 5600X")
            .WithRAM(16)
            .WithGPU("RTX 3060")
            .WithComponent("SSD 1 ТБ")
            .WithComponent("Wi-Fi 6 адаптер")
            .WithComponent("RGB-кулер")
            .Build();

        Console.WriteLine("ОРИГИНАЛдо копирования:");
        original.Display();

        Computer shallowClone = original.ShallowCopy();
        shallowClone.AdditionalComponents.Clear();
        shallowClone.AdditionalComponents.Add("Новый SSD 4 ТБ");

        Console.WriteLine("\nПосле изменения списка в SHALLOW-клоне:");
        Console.WriteLine("ОРИГИНАЛ:");
        original.Display();
        Console.WriteLine("SHALLOW-клон:");
        shallowClone.Display();

        original.AdditionalComponents.Clear();
        original.AdditionalComponents.Add("SSD 1 ТБ");
        original.AdditionalComponents.Add("Wi-Fi 6 адаптер");
        original.AdditionalComponents.Add("RGB-кулер");

        Computer deepClone = original.DeepCopy();
        deepClone.AdditionalComponents.Clear();
        deepClone.AdditionalComponents.Add("M.2 SSD 2 ТБ");
        deepClone.AdditionalComponents.Add("Корпус с подсветкой");

        Console.WriteLine("\nПосле изменения списка в DEEP-клоне:");
        Console.WriteLine("ОРИГИНАЛ:");
        original.Display();
        Console.WriteLine("DEEP-клон:");
        deepClone.Display();


        PrototypeRegistry reg1 = PrototypeRegistry.Instance;
        PrototypeRegistry reg2 = PrototypeRegistry.Instance;

        Console.WriteLine($"ReferenceEquals(reg1, reg2) → {ReferenceEquals(reg1, reg2)}");

        Computer gamingCopy = reg1.GetPrototype("gaming");
        Console.WriteLine("Получена копия прототипа \"gaming\" и изменена:");
        gamingCopy.AdditionalComponents.Add("27\" 144 Гц монитор");
        gamingCopy.Display();

        Computer gamingAgain = reg1.GetPrototype("gaming");
        Console.WriteLine("\nПовторный запрос прототипа \"gaming\" (без изменений):");
        gamingAgain.Display();

        try
        {
            reg1.GetPrototype("ultra");
        }
        catch (KeyNotFoundException ex)
        {
            
            Console.WriteLine(ex.Message);
        }

    }
}