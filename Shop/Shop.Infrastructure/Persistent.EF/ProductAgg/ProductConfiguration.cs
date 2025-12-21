using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.ProductAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.ProductAgg
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products", "Product");
            builder.HasKey(x => x.Id);

            builder.Property(p=> p.Title)
                .HasMaxLength(50)
                .HasColumnName("title")
                .IsRequired();

            builder.Property(p => p.ImageName)
                .HasColumnName("ImageName")
                .IsRequired();


            builder.Property(p => p.Description)
                .HasMaxLength(100)
                .HasColumnName("Description")
                .IsRequired();

            builder.HasIndex(b => b.Slug).IsUnique();
            builder.Property(p => p.Slug)
                .IsRequired()
                .IsUnicode(false);

            #region Product ValueObjects Mapping

            builder.OwnsOne(b => b.SeoData, option =>
            {
                option.Property(seoData => seoData.MetaDescription)
                .HasMaxLength(50)
                .HasColumnName("MetaDescription");

                option.Property(seoData => seoData.MetaTitle)
                .HasMaxLength(50)
                .HasColumnName("MetaData");

                option.Property(seoData => seoData.MetaKeyWords)
                .HasMaxLength(50)
                .HasColumnName("MetaKeyWords");

                option.Property(seoData => seoData.IndexPage)
                .HasColumnName("IndexPage");

                option.Property(seoData => seoData.Canonical)
                .HasMaxLength(50)
                .HasColumnName("Canonical");

                option.Property(seoData => seoData.Schema)
                .HasMaxLength(50)
                .HasColumnName("Schema");
            });




            #endregion

            #region Product Aggregat Childs Mapping

            builder.OwnsMany(b => b.Images, option =>
            {
                option.ToTable("Images", "Product");
                option.Property(op => op.Sequence).HasDefaultValue(1);
                option.Property(op => op.Imagename)
                .HasMaxLength(150)
                .IsRequired();

            });

            builder.OwnsMany(b => b.Specifications, option =>
            {
                option.ToTable("Specifications", "Product");
                option.Property(op => op.Value)
                .IsRequired()
                .HasMaxLength(100);
                option.Property(op => op.Key)
                .IsRequired()
                .HasMaxLength(100);
                              
            });

            #endregion
        }
    }
}
