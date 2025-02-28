using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Exceptions.SlugExcp;
using Common.Domain.Utilites;
using Common.Domain.ValueObjects;
using Shop.Domain.CategoryAgg.CategoryDomainServices;
using Shop.Domain.ProductAgg.ProductServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.CategoryAgg
{
    public class Category : AggregateRoot
    {

        public string Title { get;private set; }
        public string Slug { get; private set; }
        public SeoData SeoData { get; private set; }
        public List<Category> CategoryChild {  get; private set; } = new List<Category>();
        public long? ParentId { get; private set; }

        private Category()
        {
            
        }
        public Category(string title, string slug, SeoData seoData, ICategoryDomainServices categoryServiec)
        {
            Guard(title, slug,categoryServiec);
            Title = title;
            Slug = slug.ToSlug();
            SeoData = seoData;
            CategoryChild = new List<Category>();
        }

        public void Edit(string title, string slug, SeoData seoData, ICategoryDomainServices categoryServiec)
        {
            Guard(title, slug, categoryServiec);
            Title = title;
            Slug = slug.ToSlug();
            SeoData = seoData;
        }

        public void AddChild(string title, string slug, SeoData seoData, ICategoryDomainServices categoryServiec)
        {
            var newChild = new Category(title, slug, seoData, categoryServiec) 
            { 
                 ParentId = Id
            };
            CategoryChild.Add(newChild);
        }
        public void Guard(string title, string slug,ICategoryDomainServices categoryServiec )
        {
            NullOrEmptyDomainDataException.CheckString(title, nameof(title));
            NullOrEmptyDomainDataException.CheckString(slug, nameof(slug));
            if (categoryServiec.SlugIsExist(slug))
            {
                throw new SlugDuplictaedException();
            }
        }
    }
}
