

namespace dz6.Classes
{
    public abstract class Part
    {
        public static int id = 1;
        public static int lastID = id;
        public string Name { get; set; }
        public string Manufacturer { get; set; } 
        public decimal Price { get; set; }
        public string YearOfManufacture { get; set; }

        public Part(int ID, string name, string manufacturer, decimal price)
        {
            id = ID;
            Name = name;
            Manufacturer = manufacturer;
            Price = price;

        }

        public static int GeneratePartID()
        {
            return lastID++;
        }
        public void ApplyDiscount(decimal percent)
        {
            if (percent > 0 && percent <= 100)
                Price *= (1 - percent / 100);
        }
        public abstract void PrintInfo();
    }
}
