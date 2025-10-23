
namespace dz6.Classes
{
    internal class Car
    {
        public static int id = 1;
        public static int lastID = id;
        public string OwnerName { get; set; }
        public string MakeOfCar { get; set; }

        public Car(int ID, string ownerName, string makeOfCar)
        {
            id = ID;
            OwnerName = ownerName;
            MakeOfCar = makeOfCar;
        }

        public static int GenerateCarID()
        {
            return lastID++;
        }

        public static int CompatibilityWithPart(string manufacturer, string makeOfCar)
        {

            if (manufacturer == makeOfCar)
            {
                return 10;
            }
            else
            {
                return 0;
            }
        }
    }
}
