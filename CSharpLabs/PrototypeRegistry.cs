using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public sealed class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> _instance =
            new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());

        private readonly Dictionary<string, Computer> _prototypes;

        private PrototypeRegistry()
        {
            _prototypes = new Dictionary<string, Computer>
            {
                ["office"] = new OfficeComputerFactory().Construct(),
                ["gaming"] = new GamingComputerFactory().Construct(),
                ["home"] = new HomeComputerFactory().Construct()
            };
        }

        public static PrototypeRegistry Instance => _instance.Value;


        public Computer GetPrototype(string key)
        {
            if (_prototypes.TryGetValue(key, out Computer prototype))
            {
                return prototype.DeepCopy();
            }
            throw new ArgumentException($"Прототип с ключом '{key}' не найден.");
        }
        public void DisplayAll()
        {
            foreach (var kvp in _prototypes)
            {
                Console.WriteLine($"--- Прототип '{kvp.Key}' ---");
                kvp.Value.Display();
            }
        }
    }
}
