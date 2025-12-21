using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.CategoryAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.CategoryAgg
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {

            builder.ToTable("Categories", "dbo");

            builder.HasKey(c => c.Id);
            builder.Property(b => b.Slug)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(b=> b.Title)
                .HasMaxLength(50)
                .IsRequired();

            builder
                .HasMany(b => b.CategoryChild)
                .WithOne()
                .HasForeignKey(c => c.ParentId);

            #region Category ValueObjects Mapping
            builder.OwnsOne(b=> b.SeoData, option =>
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
        }
    }
}
