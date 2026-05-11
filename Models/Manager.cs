using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_System.Models
{
    internal class Manager
    {
        
        public int Id { get; set; }
        //cust and magr have full name, isolate it in diff class
        public Name Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [MaxLength(11)]
        public string PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }
        public string BranchCode { get; set; }
        public Branch Branch { get; set; }


    }
}
