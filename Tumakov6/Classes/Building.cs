using System;

namespace Tumakov6.Classes
{
    internal class Building
    {
        private static int buildingNum = 1;
        private static int lastBuildingNum = buildingNum;
        private int height;
        private int floors;
        private int flatsInBuilding;
        private int entrances;
        public Building(int buildingNumber, int height, int floors, int flatsInBuilding, int entrances)
        {
            buildingNum = buildingNumber;
            this.height = height;
            this.floors = floors;
            this.flatsInBuilding = flatsInBuilding;
            this.entrances = entrances;
        }
        public static int GenerateBuildingNum()
        {
            return lastBuildingNum++;
        }
        
        public static double HeightOfFloor(int height, int floors)
        {
            double heightOfFloor = height / floors;
            return heightOfFloor;
        }

        public static int FlatsInEntrance(int flatsInBuilding, int entrances)
        {
            int flatsInEntrance = flatsInBuilding / entrances;
            return flatsInEntrance;
        }

        public static int FlatsOnFloor(int flatsInEntrance, int floors)
        {
            int flatsOnFloor = flatsInEntrance / floors;
            return flatsOnFloor;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Номер дома: {buildingNum} \nКоличество этажей: {floors} \nКоличество подъездов: {entrances} \nКоличество квартир в доме: {flatsInBuilding}");
        }
    }
}
