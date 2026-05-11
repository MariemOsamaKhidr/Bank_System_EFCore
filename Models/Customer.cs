using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank_System.Enums;
using Microsoft.EntityFrameworkCore;

namespace Bank_System.Models
{

    [Index(nameof(NationalId), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]

    internal class Customer
    {
        public int Id { get; set; }
        public Name Name { get; set; }
        public string Address { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [MaxLength(11)]
        public string PhoneNumber { get; set; }
        
        public string NationalId { get; set; }
        public DateTime DateofBirth { get; set; }
        public CustomerType CustomerType { get; set; }  
       // public ICollection<Account> accounts { get; set; }
        public ICollection<CustomerAccount> CustomerAccounts { get; set; }
    }
}

