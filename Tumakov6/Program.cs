using System;
using static Tumakov6.Enums.BankAccType;
using static Tumakov6.Classes.BankAccount2;
using static Tumakov6.Classes.BankAccount3;
using Tumakov6.Classes;
using static Tumakov6.Classes.Building;

namespace Tumakov6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //7.1
            Console.WriteLine("#7.1");
            Console.WriteLine("Введите свой номер счета: ");
            var accNum = Console.ReadLine();
            Console.WriteLine("Введите свой тип банковского счета (CurrentAcc либо SavingsAcc): ");
            if (BankAcc.TryParse(Console.ReadLine(), out BankAcc accType))
            {
                Console.WriteLine("Введите сумму которую вы хотите положить:  ");
                int.TryParse(Console.ReadLine(), out int balance);
                BankAccount1 bankAcc = new BankAccount1(accNum, balance, accType);
                bankAcc.PrintInfo();
            }
            

            //7.2
            Console.WriteLine("\n#7.2");
            Console.WriteLine("Сколько счетов вы хотите создать?");
            int.TryParse(Console.ReadLine(), out int k);
            for (int i = 0; i < k; i++)
            {
                var accNumber = GenerateAccountNumber();
                Console.WriteLine("Введите свой тип банковского счета (CurrentAcc либо SavingsAcc): ");
                if(BankAcc.TryParse(Console.ReadLine(), out BankAcc accType2))
                {
                    Console.WriteLine("Введите сумму которую вы хотите положить:  ");
                    int.TryParse(Console.ReadLine(), out int balance2);
                    BankAccount2 bankAcc2 = new BankAccount2(accNumber, balance2, accType2);
                    bankAcc2.PrintInfo();
                }
                else
                {
                    Console.WriteLine("Неверно введён тип банковского счёта");
                    break;
                }
            }
            

            //7.3
            Console.WriteLine("\n#7.3");
            var accountNumber = GenerateAccNum();
            var balance3 = 0;
            Console.WriteLine("Введите свой тип банковского счета (CurrentAcc либо SavingsAcc): ");
            if (BankAcc.TryParse(Console.ReadLine(), out BankAcc accType3))
            {
                Console.WriteLine("Введите сумму которую вы хотите положить:  ");
                int.TryParse(Console.ReadLine(), out int money);
                AddMoney(money, ref balance3);
                BankAccount3 bankAcc3 = new BankAccount3(accountNumber, balance3, accType3);
                bankAcc3.PrintInfo();
                Console.WriteLine("Введите 1 - если хотите снять деньги со счета, 2 - если хотите положить деньги на счет: ");
                int.TryParse(Console.ReadLine(), out int choice);
                if (choice == 1)
                {
                    Console.WriteLine("Введите сумму которую вы хотите снять:  ");
                    int.TryParse(Console.ReadLine(), out int sum);
                    GetMoney(sum, ref balance3);
                }
                else if (choice == 2)
                {
                    Console.WriteLine("Введите сумму которую вы хотите положить:  ");
                    int.TryParse(Console.ReadLine(), out int sum);
                    AddMoney(sum, ref balance3);
                }
            }
            else
            {
                Console.WriteLine("Неверно введён тип банковского счёта");
            }
            

            //7.1 dz
            Console.WriteLine("\n#7.1 dz");
            Console.WriteLine("Сколько зданий вы хотите описать?");
            int.TryParse(Console.ReadLine(), out int q);
            for (int i = 0; i < q; i++)
            {
                int buildingNum = GenerateBuildingNum();
                Console.WriteLine("Введите количество этажей: ");
                int.TryParse(Console.ReadLine(), out int floors);
                Console.WriteLine("Введите высоту дома: ");
                int.TryParse(Console.ReadLine(), out int height);
                Console.WriteLine("Введите количество подъездов: ");
                int.TryParse(Console.ReadLine(), out int entrances);
                Console.WriteLine("Введите количество квартир в доме: ");
                int.TryParse(Console.ReadLine(), out int flatsInBuilding);
                Building building = new Building(buildingNum, height, floors, flatsInBuilding, entrances);
                building.PrintInfo();
                Console.WriteLine($"Высота этажа: {HeightOfFloor(height, floors)} м");
                Console.WriteLine($"Количество квартир в подъезде: {FlatsInEntrance(flatsInBuilding, entrances)}");
                Console.WriteLine($"Количество квартир на этаже: {FlatsOnFloor(FlatsInEntrance(flatsInBuilding, entrances), floors)}");
            }

                Console.ReadKey();
        }
    }
}
