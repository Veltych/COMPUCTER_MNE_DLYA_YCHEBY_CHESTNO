//using static COMPUCTER_MNE_DLYA_YCHEBY_CHESTNO.Builder;

//Console.WriteLine("=== Компьютер для офиса ===");
//IComputerFactory officeFactory = new OfficeComputerFactory();
//Computer officePC = officeFactory.Construct();
//officePC.Display();

//Console.WriteLine("\n=== Игровой компьютер (для учебы) ===");
//IComputerFactory gamingFactory = new GamingComputerFactory();
//Computer gamingPC = gamingFactory.Construct();
//gamingPC.Display();

//Console.WriteLine("\n=== Домашний компьютер ===");
//IComputerFactory homeFactory = new HomeComputerFactory();
//Computer homePC = homeFactory.Construct();
//homePC.Display();



//using static COMPUCTER_MNE_DLYA_YCHEBY_CHESTNO.Prototype;

//Computer original = new Computer
//{
//    CPU = "Intel Core i7-12700K",
//    RAM = 32,
//    GPU = "NVIDIA RTX 3070",
//    AdditionalComponents = new List<string>
//            {
//                "Liquid Cooling",
//                "RGB Fans",
//                "WiFi Card"
//            }
//};

//Console.WriteLine("не мой компуктер:");
//original.Display();

//Console.WriteLine("\n\n--- ShallowCopy ---");
//Computer shallowCopy = original.ShallowCopy();

////Console.WriteLine("до изменений:");
////shallowCopy.Display();

//original.AdditionalComponents[0] = "Air Cooling";
//original.AdditionalComponents.Add("Blu-ray Drive");

//Console.WriteLine("\nпосле изменений:");
//original.Display();

////Console.WriteLine("\nпосле изменений:");
////shallowCopy.Display();


//Console.WriteLine("\n\n--- DeepCopy ---");

//Computer original2 = new Computer
//{
//    CPU = "AMD Ryzen 9 5950X",
//    RAM = 64,
//    GPU = "AMD Radeon RX 6900 XT",
//    AdditionalComponents = new List<string>
//            {
//                "Custom Water Cooling",
//                "RGB RAM",
//                "Sound Card"
//            }
//};

//Console.WriteLine("мой компуктер:");
//original2.Display();

//Computer deepCopy = original2.DeepCopy();
////Console.WriteLine("\nдо изменений:");
////deepCopy.Display();

//original2.AdditionalComponents[0] = "Standard Air Cooling"; 
//original2.AdditionalComponents.Add("TV Tuner"); 

//Console.WriteLine("\nпосле изменений:");
//original2.Display();

////Console.WriteLine("\nпосле изменений:");
////deepCopy.Display();


using static COMPUCTER_MNE_DLYA_YCHEBY_CHESTNO.Singleton;


Console.WriteLine("\nПервый вызов ComputerInventory.Instance:");
ComputerInventory inventory1 = ComputerInventory.Instance;

Console.WriteLine("\nВторой вызов ComputerInventory.Instance:");
ComputerInventory inventory2 = ComputerInventory.Instance;


Console.WriteLine("Создание компьютеров:");
inventory1.CreateOfficeComputer();
inventory1.CreateGamingComputer();
inventory1.CreateHomeComputer();

inventory1.CreateCustomComputer(builder =>
{
    builder.WithCPU("AMD Ryzen 9 7950X")
           .WithRAM(128)
           .WithGPU("NVIDIA RTX 4090")
           .AddComponent("Custom Water Cooling")
           .AddComponent("10Gb Ethernet Card")
           .AddComponent("4TB NVMe SSD");
});

inventory2.CreateOfficeComputer(); 
inventory2.CreateGamingComputer();
inventory2.CreateOfficeComputer();

inventory1.DisplayAllComputers();

