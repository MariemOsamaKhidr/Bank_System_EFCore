using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_System.Models
{
    internal class Branch
    {
        [Key]
        public string Code {  get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        [MaxLength(11)]
        public string PhoneNumber { get; set; }
        public Manager Manager { get; set; }
        public ICollection<Account> Accounts { get; set; }
    }
}
