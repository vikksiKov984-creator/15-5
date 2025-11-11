using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount[] accounts = new BankAccount[2];
            accounts[0] = new BankAccount(10000.00); 
            accounts[1] = new BankAccount(5000.00);  

           
            Console.WriteLine($"Баланс счёта 1: {accounts[0].Balance:F2} руб.");
            Console.WriteLine($"Баланс счёта 2: {accounts[1].Balance:F2} руб.");

            
            Console.WriteLine("\nВыполняем перевод...");
            bool success = accounts[0].Transfer(accounts[1], 2000.00);

            if (success)
            {
                Console.WriteLine("Перевод выполнен успешно!");
            }
            else
            {
                Console.WriteLine("Перевод не выполнен.");
            }

            Console.WriteLine($"\nИтоговые балансы:");
            Console.WriteLine($"Счёт 1: {accounts[0].Balance:F2} руб.");
            Console.WriteLine($"Счёт 2: {accounts[1].Balance:F2} руб.");   
            Console.ReadLine();
        }
    }
}
