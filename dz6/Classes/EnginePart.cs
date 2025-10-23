using System;

namespace dz6.Classes
{
    public class EnginePart : Part
    {
        // Дополнительные свойства
        public string EngineType { get; set; }
        public int WarrantyMonths { get; set; }

        public EnginePart(int ID, string name, string manufacturer, decimal price, string yearOfManufacture, int warranty)
            : base(ID, name, manufacturer, price)
        {
            id = ID;
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
            YearOfManufacture = yearOfManufacture;
            WarrantyMonths = warranty;
        }

        public EnginePart(int ID, string name, string manufacturer, decimal price, string typeOfEngine)
            : base(id, name, manufacturer, price)
        {
            int id = ID;
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
            EngineType = typeOfEngine;
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"-----Деталь двигателя-----");
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Название: {Name}");
            Console.WriteLine($"Производитель: {Manufacturer}");
            Console.WriteLine($"Цена: {Price}");
            Console.WriteLine($"Тип двигателя: {EngineType}");
            Console.WriteLine($"Гарантия: {WarrantyMonths} мес.");
        }
    }
}
