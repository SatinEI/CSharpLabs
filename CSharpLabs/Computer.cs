using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    

namespace ConsoleApp5
{
    public class Computer
    {
        public string CPU { get; set; }
        public int RAM { get; set; }
        public string GPU { get; set; }
        public List<string> AdditionalComponents { get; set; } = new List<string>();

        public void Display()
        {
            Console.WriteLine($"CPU: {CPU}");
            Console.WriteLine($"RAM: {RAM} ГБ");
            Console.WriteLine($"GPU: {GPU}");
            Console.WriteLine("Дополнительные компоненты:");
            if (AdditionalComponents.Count == 0)
                Console.WriteLine("   (нет)");
            else
                foreach (var component in AdditionalComponents)
                    Console.WriteLine($"   - {component}");
        }

        public Computer ShallowCopy()
        {
            return (Computer)MemberwiseClone();
        }

        public Computer DeepCopy()
        {
            Computer other = (Computer)MemberwiseClone();
            other.AdditionalComponents = new List<string>(AdditionalComponents);
            return other;
        }
    }
}
