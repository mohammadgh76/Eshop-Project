namespace Shop.Query.Product.DTOs
{
    public class ProductDto
    {
        public string Title { get; private set; }
        public string ImageName { get; private set; }
        public string Description { get; private set; }
        public long CategoryId { get; private set; }
        public long SubCategoryId { get; private set; }
        public long SubSubCategoryId { get; private set; }
        public string Slug { get; private set; }
    }
}
