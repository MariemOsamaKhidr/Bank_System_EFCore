using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Bank_System.Data.Configurations
{
    internal class AccountConfigurations : IEntityTypeConfiguration<Account>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(c => c.AccountNumber);
            builder.Property(c => c.AccountNumber).ValueGeneratedOnAdd();   
            builder.HasMany(c=>c.Transactions).WithOne(i=>i.Account).HasForeignKey(a=>a.AccountNumber).IsRequired();

        }
    }
}
