using Common.Domain.ValueObjects;
using Common.Query;
using Common.Query.Filters;
using Shop.Domain.CategoryAgg;
using Shop.Domain.ProductAgg;
using Shop.Query.Category.DTOs;

namespace Shop.Query.Product.DTOs
{
    public class ProductDto : BaseDTO
    {
        public string Title { get;  set; }
        public string ImageName { get;  set; }
        public string Description { get; set; }
        public ProductCategoryDto Category { get; set; }
        public ProductCategoryDto SubCategory { get; set; }
        public ProductCategoryDto SubSubCategory { get; set; }
        public string Slug { get; set; }
        public SeoData SeoData { get; set; }
        public List<ProductDtoImages> Images { get; set; }
        public List<ProductDtoSpecification> Specifications { get; set; }
    }

    public class ProductCategoryDto : BaseDTO
    {
        public long Id { get; set; }
        public string Title { get;  set; }
        public string Slug { get;  set; }
        public SeoData SeoData { get;  set; }
        public long? ParentId { get; set; }
    }

    public class ProductFilterData : BaseDTO
    {
        public string Title { get; set; }
        public string ImageName { get; set; }
        public string Slug { get; set; }
    }
    public class ProductFilterResult: BaseFilter<ProductFilterData, ProductDataParams>
    {

    }

    public class ProductDataParams : BaseFilterParam
    {
        public string? Title { get; set; } = string.Empty;
        public long? Id { get; set; }
        public string? Slug { get; set; } = string.Empty;
    }
    public class ProductDtoSpecification
    {
        public string Key { get;  set; }
        public string Value { get;  set; }
    }

    public class ProductDtoImages : BaseDTO
    {
        public long ProductId { get; set; }
        public string ImageName { get;  set; }
        public int Sequence { get;  set; }
    }

}
