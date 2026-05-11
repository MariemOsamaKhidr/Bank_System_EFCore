using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank_System.Enums;

namespace Bank_System.Models
{
    internal class CustomerAccount
    {
        public int AccountNumber { get; set; }
        public int CustomerId { get; set; }
        public Account account { get; set; }
        public Customer customer { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public OwnershipType OwnershipType { get; set; }
        public AccountStatus AcoountStaus { get; set; }
        
    }
}
