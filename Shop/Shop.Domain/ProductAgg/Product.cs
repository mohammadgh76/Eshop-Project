using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Exceptions.SlugExcp;
using Common.Domain.ValueObjects;
using Shop.Domain.ProductAgg.ProductServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.ProductAgg
{
    public class Product : BaseEntity
    {


        private Product()
        {
            
        }
        
        public string Title { get;private set; }
        public string ImageName { get; private set; }
        public string Description { get; private set; }
        public long CategoryId { get; private set; }
        public long SubCategoryId { get; private set; }
        public long SubSubCategoryId { get; private set; }
        public string Slug { get; private set; }
        public SeoData SeoData { get; private set; }
        public List<ProductImages> Images { get; private set; }
        public List<ProductSpecification> Specifications { get; private set; }


        public Product(
                        string title, string imageName,
                        string description, long categoryId,
                        long subCategoryId, long subSubCategoryId,
                        string slug, SeoData seoData, IProductDomainService productDomainService)
        {
            Guard(title, imageName, slug, description, productDomainService);
            Title = title;
            ImageName = imageName;
            Description = description;
            CategoryId = categoryId;
            SubCategoryId = subCategoryId;
            SubSubCategoryId = subSubCategoryId;
            Slug = slug;
            SeoData = seoData;
        }
        public void Edit(
                        string title, string imageName,
                        string description, long categoryId,
                        long subCategoryId, long subSubCategoryId,
                        string slug, SeoData seoData, IProductDomainService productDomainService)
        {
            Guard(title, imageName, slug, description, productDomainService);
            Title = title;
            ImageName = imageName;
            Description = description;
            CategoryId = categoryId;
            SubCategoryId = subCategoryId;
            SubSubCategoryId = subSubCategoryId;
            Slug = slug;
            SeoData = seoData;
        }

        public void AddImages(ProductImages image)
        {
           Images.Add(image);
        }

        public void RemoveImages(long imageId)
        {
            var res = Images.FirstOrDefault(r=> r.Id == imageId);
            if (res != null) 
            { 
                Images.Remove(res);    
            }
        }

        public void SetSpecification(List<ProductSpecification> productSpecifications)
        {
            productSpecifications.ForEach(p => p.PrpductId = Id);
            Specifications = productSpecifications;
        }

        public void Guard(string title, string imageName, string slug,
                        string description, IProductDomainService productDomainService)
        {
            NullOrEmptyDomainDataException.CheckString(title, nameof(title));
            NullOrEmptyDomainDataException.CheckString(imageName, nameof(imageName));
            NullOrEmptyDomainDataException.CheckString(description, nameof(description));
            if (productDomainService.IsSlugExist(slug) && slug != Slug)
            {
               throw new SlugDuplictaedException();
            }

        }
    }
}
