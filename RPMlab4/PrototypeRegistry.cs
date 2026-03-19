using System;
using System.Collections.Generic;
using System.Text;

namespace RPMlab4
{
    public class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> _instance = new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());
        public static PrototypeRegistry Instance => _instance.Value;
        private readonly Dictionary<string, Computer> _prototypes;
        private PrototypeRegistry()
        {
            _prototypes = new Dictionary<string, Computer>();
            _prototypes.Add("office", new OfficeComputerFactory().Create());
            _prototypes.Add("gaming", new GamingComputerFactory().Create());
            _prototypes.Add("home", new HomeComputerFactory().Create());
        }
        public Computer GetPrototype(string key)
        {
            if (!_prototypes.TryGetValue(key, out Computer prototype))
            {
                throw new KeyNotFoundException($"Прототип с ключом '{key}' не найден в реестре.");
            }
            return prototype.DeepCopy();
        }
    }
}
