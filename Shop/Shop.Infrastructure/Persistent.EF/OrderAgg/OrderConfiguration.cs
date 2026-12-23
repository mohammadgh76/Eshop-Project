using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using Shop.Domain.OrderAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.OrderAgg
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders", "Order");

            #region Order ValueObjects Mapping
            builder.OwnsOne(b => b.Discount, option =>
            {
                option.Property(p=> p.DiscountTitle).HasDefaultValue("shop").IsRequired();
                option.Property(p => p.DiscountAmount)
                .HasMaxLength(50)
                .HasDefaultValue(10)
                .IsRequired();

            });

            builder.OwnsOne(b => b.ShippingMethod, option =>
            {
                
                option.Property(p=> p.ShippingCost)
                        .HasDefaultValue(10000)
                        .IsRequired();

                option.Property(p => p.ShippingType)
                .HasDefaultValue("T-Bax")
                        .HasMaxLength(50)
                        .IsRequired();

            });

            #endregion


            #region AggregatChild Tables Mapping

            builder.OwnsMany(order => order.Items, option => 
            {
                option.ToTable("Items", "Order");            
                option.Property(ItemsProperty=> ItemsProperty.Count).HasDefaultValue(1);
                option.Property(ItemsProperty => ItemsProperty.Price).HasDefaultValue(10);

            });

            builder.OwnsOne(order => order.Address, option =>
            {
                option.ToTable("Adrress", "Order");

                option.Property(adrressProperty => adrressProperty.Shire).HasMaxLength(50);
                option.Property(adrressProperty => adrressProperty.Name).HasMaxLength(50);
                option.Property(adrressProperty => adrressProperty.Family).HasMaxLength(50);
                option.Property(adrressProperty => adrressProperty.City).HasMaxLength(50);
                option.Property(adrressProperty => adrressProperty.PhoneNumber).HasMaxLength(11);
                option.Property(adrressProperty => adrressProperty.NationalCode).HasMaxLength(10);
                option.Property(adrressProperty => adrressProperty.PostalCode).HasMaxLength(10);
                option.Property(adrressProperty => adrressProperty.PostalAddress).HasMaxLength(150);

            });

            #endregion
        }
    }
}
