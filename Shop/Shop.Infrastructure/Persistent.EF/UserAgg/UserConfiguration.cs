using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.UserAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.UserAgg
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users", "User");

            builder.HasIndex(b => b.PhoneNumber).IsUnique();
            builder.HasIndex(b => b.Email).IsUnique();

            builder.Property(b => b.Email)
                .IsRequired(false)
                .HasMaxLength(256);

            builder.Property(b => b.PhoneNumber)
                .IsRequired()
                .HasMaxLength(11);

            builder.Property(b => b.Name)
                .IsRequired(false)

               .HasMaxLength(80);

            builder.Property(b => b.Family)
                .IsRequired(false)
                .HasMaxLength(80);

            builder.Property(b => b.Password)
                .IsRequired()
                .HasMaxLength(50);


            #region User Aggregat Childs Mapping

            builder.OwnsMany(b => b.Tokens, op =>
            {
                op.HasKey(op => op.Id);
                op.ToTable("Tokens", "User");

                op.Property(a => a.JwtHashedToken)
                .   IsRequired().HasMaxLength(250);

                op.Property(a => a.JwtHashedTokenRefreshToken)
                    .IsRequired().HasMaxLength(250);

                op.Property(a => a.Device)
                    .IsRequired().HasMaxLength(100);

                op.Property(a => a.TokenFamilyId).IsRequired();
                op.Property(a => a.IsConsumed).IsRequired();
                op.Property(a => a.IsRevoked).IsRequired();
                op.Property(a => a.ReplacedByTokenId);
                op.Property(a => a.RowVersion).IsRowVersion().IsConcurrencyToken();
                //op.HasIndex(a => a.JwtHashedTokenRefreshToken).IsUnique();
                op.HasIndex(a => a.TokenFamilyId);
            });

            builder.OwnsMany(b => b.Addresses, op =>
            {
                op.ToTable("Addresses", "User");
                op.HasIndex(b=> b.UserId);
                op.Property(b => b.Shire)
                     .IsRequired().HasMaxLength(100);

                op.Property(b => b.City)
                    .IsRequired().HasMaxLength(100);

                op.Property(b => b.Name)
                   .IsRequired().HasMaxLength(50);

                op.Property(b => b.Family)
                    .IsRequired().HasMaxLength(50);


                op.Property(b => b.NationalCode)
                    .IsRequired().HasMaxLength(10);

                op.Property(b => b.PostalCode)
                    .IsRequired().HasMaxLength(20);

                op.Property(b => b.PhoneNumber)
                .IsRequired().HasMaxLength(11);

            }
            );


            builder.OwnsMany(b => b.Wallets, op =>
            {
                op.ToTable("Wallets", "User");
                op.HasIndex(b => b.UserId);

                op.Property(b => b.Desciption)
                    .IsRequired(false)
                    .HasMaxLength(500);
            });

            builder.OwnsMany(b => b.Roles, option =>
            {
                option.ToTable("Roles", "User");
                option.HasIndex(b => b.UserId);
            });
        }
                #endregion
    }
}
