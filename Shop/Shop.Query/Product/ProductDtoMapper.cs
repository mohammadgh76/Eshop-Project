using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Product.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Product
{
    public static class ProductDtoMapper
    {
        public static ProductDto Map(this Domain.ProductAgg.Product product)
        {
            return new ProductDto()
            {
                Id = product.Id,
                Description = product.Description,
                ImageName = product.ImageName,
                DateTime = product.CreationDate,
                Slug = product.Slug,
                SeoData = product.SeoData,
                Title = product.Title,
                Specifications = product.Specifications
                       .Select(s => new ProductDtoSpecification() { Key = s.Key, Value = s.Value }).ToList(),
                Images = product.Images.Select(s => new ProductDtoImages() 
                { ImageName = s.Imagename, 
                    Sequence = s.Sequence, 
                    ProductId = product.Id,
                    Id = s.Id,
                    DateTime = s.CreationDate}
                ).ToList(),
                Category = new ProductCategoryDto { Id = product.CategoryId },
                SubCategory = new ProductCategoryDto { Id = product.SubCategoryId },
                SubSubCategory = new ProductCategoryDto { Id = product.SubSubCategoryId }
            };
        }

        public static ProductFilterData MapProductToFilterDataDto(this Domain.ProductAgg.Product product)
        {
            return new ProductFilterData()
            {
                    Id = product.Id, 
                    DateTime = product.CreationDate, 
                    ImageName = product.ImageName, 
                    Slug = product.Slug, 
                    Title = product.Title,
            };
        }

        public static void SetCategoriesIDs(this ProductDto product , ShopContext shopContext)
        {
            var category = shopContext.Categories.Where(a => a.Id == product.Category.Id)
                .Select(s => new ProductCategoryDto()
                {
                    Id = product.Id,
                    DateTime = product.DateTime,
                    SeoData = product.SeoData,
                    Slug = product.Slug,
                    Title = product.Title,
                    ParentId = s.ParentId,

                }).ToList();

            if (product.SubSubCategory != null)
            {
                var Subcategory = shopContext.Categories
                    .Where(a => a.Id == product.SubSubCategory.Id)
                    .Select(s => new ProductCategoryDto()
                    {
                        Id = product.Id,
                        DateTime = product.DateTime,
                        SeoData = product.SeoData,
                        Slug = product.Slug,
                        Title = product.Title,
                        ParentId = s.ParentId,

                    }).ToList();
            }


            if (product.SubSubCategory != null)
            {
                var SubSubcategory = shopContext.Categories.Where(a => a.Id == product.SubSubCategory.Id)
                .Select(s => new ProductCategoryDto()
                {
                    Id = product.Id,
                    DateTime = product.DateTime,
                    SeoData = product.SeoData,
                    Slug = product.Slug,
                    Title = product.Title,
                    ParentId = s.ParentId,

                }).ToList();
            }
        }
    }
}
