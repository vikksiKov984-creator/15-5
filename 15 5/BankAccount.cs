using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_5
{
    internal class BankAccount
    {
        public double Balance { get; private set; }

       
        public BankAccount(double initialBalance)
        {
            if (initialBalance >= 0)
            {
                Balance = initialBalance;
            }
            else
            {
                Balance = 0;
                Console.WriteLine("Начальный баланс не может быть отрицательным. Установлен 0.");
            }
        }

        
        public bool Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма внесения должна быть больше 0.");
                return false;
            }

            Balance += amount;
            Console.WriteLine($"Внесено: {amount:F2} руб. Новый баланс: {Balance:F2} руб.");
            return true;
        }

        public bool Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма снятия должна быть больше 0.");
                return false;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Недостаточно средств на счёте для снятия.");
                return false;
            }

            Balance -= amount;
            Console.WriteLine($"Снято: {amount:F2} руб. Новый баланс: {Balance:F2} руб.");
            return true;
        }

        
        public bool Transfer(BankAccount target, double amount)
        {
            if (target == null)
            {
                Console.WriteLine("Ошибка: целевой счёт не указан.");
                return false;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Сумма перевода должна быть больше 0.");
                return false;
            }

            if (amount > Balance)
            {
                Console.WriteLine("На счёте недостаточно средств для перевода.");
                return false;
            }

           
            Balance -= amount;
            
            target.Balance += amount;

            Console.WriteLine($"Переведено: {amount:F2} руб. на счёт {target.GetHashCode()}.");
            Console.WriteLine($"Ваш баланс после перевода: {Balance:F2} руб.");
            return true;
        }
    }
}

