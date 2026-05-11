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
    internal class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            //manager to branch
            builder.HasKey(i=>i.Id); 
            builder.HasOne(c => c.Branch)   
                   .WithOne(m => m.Manager)
                   .HasForeignKey<Manager>(m => m.BranchCode).IsRequired(); 
        }
    }
}
