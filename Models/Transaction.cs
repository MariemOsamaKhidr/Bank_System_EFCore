using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank_System.Enums;

namespace Bank_System.Models
{
    internal class Transaction
    {
        public int TransNumber { get; set; }
        public DateTime TransDate { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public int AccountNumber { get; set; }
        public TransactionType TransactionType { get; set; }
        public Account Account { get; set; }

    }
}
