using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_5
{
    internal interface IAccountOperations
    {
        bool Deposit(double amount);  // Внести деньги
        bool Withdraw(double amount); // Снять деньги
    }

}
