using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank_System.Enums;

namespace Bank_System.Models
{
    internal class Account
    {
        public int AccountNumber { get; set; }
        public decimal AccountBalance { get; set; } 
        public AccountType AccountType { get; set; }
        public DateTime OpeningDate { get; set; }
        public string BranchCode { get; set; }
        public Branch Branch { get; set; }
        //public ICollection<Customer> customers { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<CustomerAccount> CustomerAccounts { get; set; }
    }
}

