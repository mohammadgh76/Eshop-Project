using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.RoleAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.RoleAgg
{
    internal class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("roles", "role");

            builder.HasKey(x => x.Id);
            builder.Property(b=> b.Title)
                .HasMaxLength(50)
                .IsRequired();

            builder.OwnsMany(b => b.Permissions, option =>
            {
                option.ToTable("permission", "role");
            });
        }
    }
}
