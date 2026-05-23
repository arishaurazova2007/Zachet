using System;
using System.Collections.Generic;
namespace Zachet
{
    internal class Budget
    {
        public List<Expense> Expenses { get; set; }
        public decimal MonthlyLimit { get; set; }
        public Budget()
        {
            Expenses = new List<Expense>();
            MonthlyLimit = 1000000;
        }
    }
}
