using System;
namespace Zachet
{
    internal class Expense
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsRequired { get; set; }//обязательная ли трата
    }
}
