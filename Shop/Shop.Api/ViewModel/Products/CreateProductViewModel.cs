using Common.Domain.ValueObjects;
using Newtonsoft.Json;

namespace Shop.Api.ViewModel.Products
{
    public class CreateProductViewModel
    {
        public string Title { get; set; }
        public IFormFile ImageFile { get; set; }
        public string Description { get; set; }
        public long CategoryId { get; set; }
        public long SubCategoryId { get; set; }
        public long SecondarySubCategoryId { get; set; }
        public string Slug { get; set; }
        public SeoDataViewModel SeoData { get; set; }
        public string Specifications { get; set; }

        public Dictionary<string, string> GetSpecification()
        {
            return JsonConvert.DeserializeObject<Dictionary<string, string>>(Specifications);
        }
    }
    public class EditProductViewModel
    {
        public long ProductId { get; set; }
        public string Title { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string Description { get; set; }
        public long CategoryId { get; set; }
        public long SubCategoryId { get; set; }
        public long SecondarySubCategoryId { get; set; }
        public string Slug { get; set; }
        public SeoDataViewModel SeoData { get; set; }
        public string Specifications { get; set; }

        public Dictionary<string, string> GetSpecification()
        {
            // 1. بررسی می کنیم که رشته Specifications خالی یا null نباشه.
            if (string.IsNullOrWhiteSpace(Specifications))
            {
                // اگر خالی بود، یک Dictionary خالی برمی گردونیم تا خطا نده.
                return new Dictionary<string, string>();
            }

            try
            {
                // 2. حالا سعی می کنیم رشته رو به Dictionary تبدیل کنیم.
                return JsonConvert.DeserializeObject<Dictionary<string, string>>(Specifications);
            }
            catch (Newtonsoft.Json.JsonReaderException)
            {
                // 3. اگر تبدیل به JSON با شکست مواجه شد، به جای خطا دادن، باز هم یک Dictionary خالی برمی گردونیم.
                return new Dictionary<string, string>();
            }
        }
    }
    public class SeoDataViewModel
    {
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaKeyWords { get; set; }
        public bool IndexPage { get; set; }
        public string? Canonical { get; set; }
        public string? Schema { get; set; }

        public SeoData Map()
        {
            return new SeoData(MetaTitle, MetaDescription, MetaKeyWords, Schema, IndexPage, Canonical);
        }

    }
}
