using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank_System.Data.Configurations
{
    internal class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.HasKey(ca => new { ca.AccountNumber, ca.CustomerId });
            builder.HasOne(a=>a.customer).WithMany(c=>c.CustomerAccounts).HasForeignKey(c=>c.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(a => a.account).WithMany(b => b.CustomerAccounts).HasForeignKey(b => b.AccountNumber)
               . OnDelete(DeleteBehavior.Cascade); ;
                ;

        }
    }
}
