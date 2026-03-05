using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COMPUCTER_MNE_DLYA_YCHEBY_CHESTNO
{
    internal class Prototype
    {
        public class Computer : ICloneable
        {
            public string CPU { get; set; }
            public int RAM { get; set; } // in GB
            public string GPU { get; set; }
            public List<string> AdditionalComponents { get; set; }

            public Computer()
            {
                AdditionalComponents = new List<string>();
            }

            public void Display()
            {
                Console.WriteLine($"CPU: {CPU}");
                Console.WriteLine($"RAM: {RAM} GB");
                Console.WriteLine($"GPU: {GPU}");
                Console.WriteLine("Additional Components:");

                if (AdditionalComponents != null && AdditionalComponents.Count > 0)
                {
                    foreach (var component in AdditionalComponents)
                    {
                        Console.WriteLine($"  - {component}");
                    }
                }
                else
                {
                    Console.WriteLine("No additional components");
                }
            }

            public Computer ShallowCopy ()
            {
                return (Computer)this.MemberwiseClone();
            }

            public Computer DeepCopy()
            {
                Computer copy = new Computer
                {
                    CPU = this.CPU,
                    RAM = this.RAM,
                    GPU = this.GPU,
                    AdditionalComponents = this.AdditionalComponents != null
                ? new List<string>(this.AdditionalComponents)
                : new List<string>()
                };
                return copy;
            }

            public object Clone()
            {
                return DeepCopy();
            }
        }
    }
}
