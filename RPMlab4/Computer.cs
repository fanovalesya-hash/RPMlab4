using System;
using System.Collections.Generic;
using System.Text;

namespace RPMlab4
{
    public  class Computer
    {
        private string _cpu;
        private int _ram;
        private string _gpu;
        private List<string> _additionalComponents;

        public string CPU
        {
            get { return _cpu; }
            set { _cpu = value; }
        }

        public int RAM
        {
            get { return _ram; }
            set { _ram = value; }
        }

        public string GPU
        {
            get { return _gpu; }
            set { _gpu = value; }
        }

        public List<string> AdditionalComponents
        {
            get { return _additionalComponents; }
            private set { _additionalComponents = value; }
        }

        public Computer()
        {
            _additionalComponents = new List<string>();
        }

        public void Display()
        {
            Console.WriteLine("Computer configuration:");
            Console.WriteLine($"Processor: {(_cpu ?? "not specified")}");
            Console.WriteLine($"RAM: {_ram} GB" + (_ram <= 0 ? " (not specified)" : ""));
            Console.WriteLine($"Video card: {(_gpu ?? "not specified")}");

            Console.WriteLine("Additional Components:");
            if (_additionalComponents.Count == 0)
            {
                Console.WriteLine(" nope ");
            }
            else
            {
                foreach (var item in _additionalComponents)
                {
                    Console.WriteLine($" - {item}");
                }
            }
            
        }
        public Computer ShallowCopy()
        {
            return (Computer)this.MemberwiseClone();
        }

        public Computer DeepCopy()
        {
            Computer clone = (Computer)this.MemberwiseClone();
            clone.AdditionalComponents = new List<string>(this.AdditionalComponents);
            return clone;
        }

    }
}
