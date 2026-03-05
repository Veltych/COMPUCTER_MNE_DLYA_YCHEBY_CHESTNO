using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COMPUCTER_MNE_DLYA_YCHEBY_CHESTNO
{
    internal class Singleton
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
                    for (int i = 0; i < AdditionalComponents.Count; i++)
                    {
                        Console.WriteLine($"  {i + 1}. {AdditionalComponents[i]}");
                    }
                }
                else
                {
                    Console.WriteLine("  No additional components");
                }
            }

            public Computer ShallowCopy()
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

        // Класс ComputerBuilder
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
                if (components != null)
                {
                    _computer.AdditionalComponents.AddRange(components);
                }
                return this;
            }

            public ComputerBuilder AddComponent(string component)
            {
                if (!string.IsNullOrEmpty(component))
                {
                    _computer.AdditionalComponents.Add(component);
                }
                return this;
            }

            public Computer Build()
            {
                return _computer;
            }
        }

        // Интерфейс фабрики
        public interface IComputerFactory
        {
            Computer Construct();
        }

        // Фабрики
        public class OfficeComputerFactory : IComputerFactory
        {
            public Computer Construct()
            {
                return new ComputerBuilder()
                    .WithCPU("Intel Core i5-12400")
                    .WithRAM(16)
                    .WithGPU("Integrated Graphics")
                    .WithComponents(new List<string> {
                "Microsoft Office Pre-installed",
                "WiFi 6 Card",
                "512GB SSD"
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
                    .WithGPU("NVIDIA RTX 4080 16GB")
                    .WithComponents(new List<string> {
                "Liquid Cooling System",
                "RGB Lighting Kit",
                "2TB NVMe SSD"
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
                "HD Webcam",
                "WiFi Card",
                "256GB SSD + 1TB HDD"
                    })
                    .Build();
            }
        }
        public sealed class ComputerInventory
        {
            private static readonly Lazy<ComputerInventory> _lazyInstance =
                new Lazy<ComputerInventory>(() => new ComputerInventory());

            private List<Computer> _inventory;

            private Dictionary<string, int> _computerTypes;

            private Dictionary<string, IComputerFactory> _factories;

            private ComputerInventory()
            {
                _inventory = new List<Computer>();
                _computerTypes = new Dictionary<string, int>();
                _factories = new Dictionary<string, IComputerFactory>();

                _factories["Office"] = new OfficeComputerFactory();
                _factories["Gaming"] = new GamingComputerFactory();
                _factories["Home"] = new HomeComputerFactory();

                _computerTypes["Office"] = 0;
                _computerTypes["Gaming"] = 0;
                _computerTypes["Home"] = 0;
                _computerTypes["Custom"] = 0;

                Console.WriteLine("[ComputerInventory] Экземпляр создан (ленивая инициализация)");
            }

            public static ComputerInventory Instance => _lazyInstance.Value;

            public int Count => _inventory.Count;

            public Computer this[int index]
            {
                get
                {
                    if (index >= 0 && index < _inventory.Count)
                        return _inventory[index];
                    throw new IndexOutOfRangeException("Компьютер не найден");
                }
            }

            public void AddComputer(Computer computer, string type = "Custom")
            {
                if (computer == null)
                    throw new ArgumentNullException(nameof(computer));

                _inventory.Add(computer);

                if (_computerTypes.ContainsKey(type))
                {
                    _computerTypes[type]++;
                }
                else
                {
                    _computerTypes["Custom"]++;
                }

                Console.WriteLine($"Компьютер типа '{type}' добавлен. Всего: {_inventory.Count}");
            }

            public bool RemoveComputer(int index)
            {
                if (index >= 0 && index < _inventory.Count)
                {
                    _inventory.RemoveAt(index);
                    Console.WriteLine($"Компьютер #{index + 1} удален");
                    return true;
                }
                return false;
            }

            public Computer CreateOfficeComputer()
            {
                var computer = _factories["Office"].Construct();
                AddComputer(computer, "Office");
                return computer;
            }

            public Computer CreateGamingComputer()
            {
                var computer = _factories["Gaming"].Construct();
                AddComputer(computer, "Gaming");
                return computer;
            }

            public Computer CreateHomeComputer()
            {
                var computer = _factories["Home"].Construct();
                AddComputer(computer, "Home");
                return computer;
            }

            public Computer CreateCustomComputer(Action<ComputerBuilder> buildAction)
            {
                var builder = new ComputerBuilder();
                buildAction(builder);
                var computer = builder.Build();
                AddComputer(computer, "Custom");
                return computer;
            }

            public void DisplayAllComputers()
            {
                if (_inventory.Count == 0)
                {
                    Console.WriteLine("\nИнвентарь пуст");
                    return;
                }

                Console.WriteLine("\n" + new string('=', 50));
                Console.WriteLine($"СПИСОК ВСЕХ КОМПЬЮТЕРОВ (Всего: {_inventory.Count})");
                Console.WriteLine(new string('=', 50));

                for (int i = 0; i < _inventory.Count; i++)
                {
                    Console.WriteLine($"\n--- Компьютер #{i + 1} ---");
                    _inventory[i].Display();
                }
            }

            public List<Computer> FindComputers(Func<Computer, bool> predicate)
            {
                return _inventory.Where(predicate).ToList();
            }

            public void Clear()
            {
                _inventory.Clear();
                foreach (var type in _computerTypes.Keys.ToList())
                {
                    _computerTypes[type] = 0;
                }
                Console.WriteLine("Инвентарь очищен");
            }

            public static bool IsInstanceCreated => _lazyInstance.IsValueCreated;
        }
    }
}