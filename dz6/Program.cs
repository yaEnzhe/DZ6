using dz6.Classes;
using System;
using System.Collections.Generic;
using static dz6.Classes.Part;
using static dz6.Classes.Car;


namespace dz6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car(GenerateCarID(), "Миша", "Toyota");
            Console.WriteLine("Клиент в магазине запчастей: ");
            Console.WriteLine($"Имя: {car1.OwnerName} \nМарка машины: {car1.MakeOfCar}\n");
            Console.WriteLine("----- КАТАЛОГ ЗАПЧАСТЕЙ -----\n");
            EnginePart piston = new EnginePart(GeneratePartID(), "Поршень", "BMW", 2500, "2012", 24);
            EnginePart camshaft = new EnginePart(GeneratePartID(), "Распредвал", "Toyota", 1800, "Gasoline");
            BrakePart brakePads = new BrakePart(GeneratePartID(), "Тормозные колодки", "Brembo", 1200, "Гоночный автомобиль", "Карбон-керамика");
            BrakePart brakeDisk = new BrakePart(GeneratePartID(), "Тормозной диск", "Lexus", 800, "Да");
            var compatibilityPiston = CompatibilityWithPart(piston.Manufacturer, car1.MakeOfCar);
            var compatibilityCamshaft = CompatibilityWithPart(camshaft.Manufacturer, car1.MakeOfCar);
            // Создаем коллекцию деталей
            var parts = new List<Part> { piston, camshaft, brakePads, brakeDisk};
            foreach (var part in parts)
            {
                part.PrintInfo();
            }
            Console.WriteLine("==================================================================");
            Console.WriteLine($"Совместимость поршня BMW с машиной клиента: {compatibilityPiston}/10 \nСовместимость распредвала Toyota с машиной клиента: {compatibilityCamshaft}/10");
        }
    }
}
