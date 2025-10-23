using System;
using static Tumakov6.Enums.BankAccType;

namespace Tumakov6.Classes
{
    internal class BankAccount2
    {
        private static ulong accNum = 10000000000000000000;
        private static ulong lastAccNum = accNum;
        private int balance;
        private BankAcc accType;
        public BankAccount2(ulong accountNum, int balance, BankAcc accType)
        {
            accNum = accountNum;
            this.balance = balance;
            this.accType = accType;
        }

        public static ulong GenerateAccountNumber()
        {
            return lastAccNum++;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Номер счета: {accNum} \nТип счёта: {accType} \nБаланс: {balance} р.");
        }
    }
}
