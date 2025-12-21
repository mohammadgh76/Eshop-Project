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
using static System.Net.Mime.MediaTypeNames;

namespace Shop.Domain.ProductAgg
{
    public class Product : BaseEntity
    {

        
        public string Title { get;private set; }
        public string ImageName { get; private set; }
        public string Description { get; private set; }
        public long CategoryId { get; private set; }
        public long SubCategoryId { get; private set; }
        public long SubSubCategoryId { get; private set; }
        public string Slug { get; private set; }
        public SeoData SeoData { get; private set; }
        public List<ProductImages> Images { get; private set; } = new List<ProductImages>();
        public List<ProductSpecification> Specifications { get; private set; } = new List<ProductSpecification>();


        private Product()
        {
            
        }
        public Product(
                        string title, string imageName,
                        string description, long categoryId,
                        long subCategoryId, long subSubCategoryId,
                        string slug, SeoData seoData, IProductDomainService productDomainService)
        {
            Guard(title,slug, description, productDomainService);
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
                        string title,
                        string description, long categoryId,
                        long subCategoryId, long subSubCategoryId,
                        string slug, SeoData seoData, IProductDomainService productDomainService)
        {
            Guard(title,slug, description, productDomainService);
            Title = title;
            Description = description;
            CategoryId = categoryId;
            SubCategoryId = subCategoryId;
            SubSubCategoryId = subSubCategoryId;
            Slug = slug;
            SeoData = seoData;
        }

        public void AddImages(ProductImages image)
        {
            image.PrpductId = Id;
            Images.Add(image);
        }

        public string RemoveImages(long imageId)
        {
            var res = Images.FirstOrDefault(r=> r.Id == imageId);
            if (res == null) 
            {
                throw new InvalidDomainDataException("تصویر یافت نشد");
            }
            string name = FindProductImageName(imageId);
            Images.Remove(res);
            return name;
        }

        public string FindProductImageName(long imageId)
        {
            var res = Images.FirstOrDefault(r => r.Id == imageId);
            if (res == null)
            {
                throw new InvalidDomainDataException("تصویر یافت نشد");
            }
            string name = res.Imagename;
            return name;
        }

        public void SetImageName(string imageName)
        {
            NullOrEmptyDomainDataException.CheckString(imageName, nameof(imageName));

            ImageName = imageName;
        }

        public void SetSpecification(List<ProductSpecification> specifications)
        {
            specifications.ForEach(s => s.ProductId = Id);
            Specifications = specifications;
        }

        public void Guard(string title,string slug,
                        string description, IProductDomainService productDomainService)
        {
            NullOrEmptyDomainDataException.CheckString(title, nameof(title));
            NullOrEmptyDomainDataException.CheckString(description, nameof(description));
            if (productDomainService.IsSlugExist(slug) && slug != Slug)
            {
               throw new SlugDuplictaedException();
            }

        }
    }
}
