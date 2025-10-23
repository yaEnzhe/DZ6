using System;
using static Tumakov6.Enums.BankAccType;
namespace Tumakov6.Classes
{
    internal class BankAccount1
    {
        private string accNum;
        private int balance;
        private BankAcc accType;
        public BankAccount1(string accNum, int balance, BankAcc accType)
        {
            this.accNum = accNum;
            this.balance = balance;
            this.accType = accType;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Номер счета: {accNum} \nТип счёта: {accType} \nБаланс: {balance} р.");
        }
    }
}
