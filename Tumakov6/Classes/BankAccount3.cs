using System;
using static Tumakov6.Enums.BankAccType;

namespace Tumakov6.Classes
{
    internal class BankAccount3
    {
        private static ulong lastAccNum = 10000000000000000000;
        private ulong accNum;
        private int balance;
        private BankAcc accType;
        public BankAccount3(ulong accNum, int balance, BankAcc accType)
        {
            this.accNum = accNum;
            this.balance = balance;
            this.accType = accType;
        }

        public static ulong GenerateAccNum()
        {
            return lastAccNum++;
        }

        public static void AddMoney(int money, ref int balance3)
        {
            balance3 = balance3 + money;
            Console.WriteLine($"Баланс: {balance3} р.");
        }

        public static void GetMoney(int sum, ref int balance3)
        {
            if (sum <= balance3)
            {
                balance3 = balance3 - sum;
                Console.WriteLine($"Вы сняли {sum} р.");
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Номер счета: {accNum} \nТип счёта: {accType} \nБаланс: {balance} р.");
        }
    }
}
