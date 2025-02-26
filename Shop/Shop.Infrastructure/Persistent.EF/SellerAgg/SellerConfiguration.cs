using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.SellerAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.SellerAgg
{
    public class SellerConfiguration : IEntityTypeConfiguration<Seller>
    {
        public void Configure(EntityTypeBuilder<Seller> builder)
        {
            builder.ToTable("Sellers" , "Seller");
            builder.HasKey(x => x.Id);

            builder.Property(b=> b.ShopName)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(b => b.NationalCode).IsUnique();
            builder.Property(b => b.NationalCode)
                .HasMaxLength(10)
                .IsRequired();


            builder.OwnsMany(b=> b.Inventories, option =>
            {
                option.ToTable("Inventories", "Seller");

                option.HasKey(b => b.Id);
                option.HasIndex(b => b.ProductId);
                option.HasIndex(b => b.SellerId);

                option.Property(op => op.Price)
                .IsRequired()
                .HasDefaultValue(10000);

                option.Property(op => op.Count)
                .IsRequired()
                .HasDefaultValue(1);

                option.Property(op => op.DiscountPercent)
                .IsRequired()
                .HasDefaultValue(0);


            });
        }
    }
}
