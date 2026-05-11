using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Bank_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Options;

namespace Bank_System.Data
{
    internal class AppDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=Bank_System;Trusted_Connection=True;TrustServerCertificate = true");
           
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
       
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Account> accounts { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<Manager> managers { get; set; }
        public DbSet<Transaction> transactions { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }

    }
}
