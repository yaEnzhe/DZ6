using System;

namespace dz6.Classes
{
    public class BrakePart : Part
    {
        // Дополнительные свойства
        public string VehicleType { get; set; }
        public string Material { get; set; }
        public string IsEcoFriendly { get; set; }

        public BrakePart(int ID, string name, string manufacturer, decimal price,
                        string vehicleType, string material)
            : base(id, name, manufacturer, price)
        {
            id = ID;
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
            VehicleType = vehicleType;
            Material = material;
        }

        public BrakePart(int ID, string name, string manufacturer, decimal price, string isEcoFriendly)
            : base(id, name, manufacturer, price)
        {
            IsEcoFriendly = isEcoFriendly;
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"----- Тормозная деталь -----");
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Название: {Name}");
            Console.WriteLine($"Производитель: {Manufacturer}");
            Console.WriteLine($"Цена: {Price}");
            Console.WriteLine($"Тип транспорта: {VehicleType}");
            Console.WriteLine($"Материал: {Material}");
            Console.WriteLine($"Экологичный: {IsEcoFriendly}");
        }
    }
}
