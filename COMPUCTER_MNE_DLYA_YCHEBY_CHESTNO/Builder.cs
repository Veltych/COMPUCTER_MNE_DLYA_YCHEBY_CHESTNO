using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COMPUCTER_MNE_DLYA_YCHEBY_CHESTNO
{
    internal class Builder
    {
        //BUILDER AKA STROITEL
        public class Computer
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

                if ( AdditionalComponents != null && AdditionalComponents.Count > 0 )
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
        }

        public class ComputerBuilder
        {
            private Computer _computer;

            public ComputerBuilder()
            {
                _computer = new Computer();
            }

            public ComputerBuilder WithCPU(string CPU)
            {
                _computer.CPU = CPU;
                return this;
            }

            public ComputerBuilder WithRAM(int RAM)
            {
                _computer.RAM = RAM;
                return this;
            }

            public ComputerBuilder WithGPU(string GPU)
            {
                _computer.GPU = GPU;
                return this;
            }

            public ComputerBuilder WithComponents(List<string> components)
            {
                _computer.AdditionalComponents.AddRange(components);
                return this;
            }

            public ComputerBuilder AddComponent(string component)
            {
                _computer.AdditionalComponents.Add(component);
                return this;
            }

            public Computer Build()
            {
                return _computer;
            }
        }
        public interface IComputerFactory
        {
            Computer Construct();
        }
        public class OfficeComputerFactory : IComputerFactory
        {
            public Computer Construct()
            {
                return new ComputerBuilder()
                    .WithCPU("Intel Core i5-12400")
                    .WithRAM(16)
                    .WithGPU("Integrated Graphics")
                    .WithComponents(new List<string> {
                        "Office Suite Pre-installed",
                        "WiFi Card",
                        "SSD 512GB"
                    })
                    .Build();
                    }
        }

        public class GamingComputerFactory : IComputerFactory
        {
            public Computer Construct()
            {
                return new ComputerBuilder()
                    .WithCPU("Intel Core i9-13900K")
                    .WithRAM(32)
                    .WithGPU("NVIDIA RTX 4080")
                    .WithComponents(new List<string> {
                        "Liquid Cooling System",
                        "RGB Lighting",
                        "SSD 2TB",
                        "Gaming Chair with podsvetka (ynitaz)"
                    })
                    .Build();
            }
        }

        public class HomeComputerFactory : IComputerFactory
        {
            public Computer Construct()
            {
                return new ComputerBuilder()
                    .WithCPU("AMD Ryzen 5 5600G")
                    .WithRAM(8)
                    .WithGPU("Integrated Radeon Graphics")
                    .WithComponents(new List<string> {
                        "stakan",
                        "WiFi Card",
                        "SSD 256GB",
                        "Basic Speakers"
                    })
                    .Build();
            }
        }
    }
}
