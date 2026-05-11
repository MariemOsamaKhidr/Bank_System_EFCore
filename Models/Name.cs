using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Bank_System.Models
{
    [Owned]
    internal class Name
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
