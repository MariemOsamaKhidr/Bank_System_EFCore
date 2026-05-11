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
    internal class BranchConfigurations : IEntityTypeConfiguration<Branch>
    {
        void IEntityTypeConfiguration<Branch>.Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(k => k.Code);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.HasMany(c => c.Accounts).WithOne(c => c.Branch).HasForeignKey(c => c.BranchCode).IsRequired();
                
        }
    }
}
