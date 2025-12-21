using Common.Query;
using Common.Query.Filters;
using Shop.Query.Category.DTOs;

namespace Shop.Query.Product.DTOs
{
    public class ProductShopDataParams : BaseFilterParam
    {

        public string? CategorySlug { get; set; } = "";
        public string? Search { get; set; } = "";
        public bool OnlyAvailableProducts { get; set; } = false;
        public bool JustHasDiscount { get; set; } = false;
        public ProductSearchOrderBy SearchOrderBy { get; set; } = ProductSearchOrderBy.Cheapest;
    }


    public enum ProductSearchOrderBy
    {
        Latest,
        Expensive,
        Cheapest,
    }

    public class ProductShopResult : BaseFilter<ProductShopDto, ProductShopDataParams>
    {
        public CetegoryDTO? CategoryDto { get; set; }
    }

    public class ProductShopDto : BaseDTO
    {
        public string Title { get; set; }
        public string Slug { get; set; }
        public long InventoryId { get; set; }
        public int Price { get; set; }
        public int DiscountPercent { get; set; }
        public string ImageName { get; set; }

        public int TotalPrice
        {
            get
            {
                var discount = Price * DiscountPercent / 100;
                return Price - discount;
            }
        }
    }
}
