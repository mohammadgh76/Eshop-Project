using Shop.Domain.CategoryAgg;
using Shop.Query.Category.DTOs;
using System.Collections.Generic;

namespace Shop.Query.Category
{
    public static class CategoryMapper
    {
        public static CetegoryDTO? Map(this Domain.CategoryAgg.Category? category)
        {
            if (category == null)
                return null;

            return new CetegoryDTO()
            {
                Title = category.Title,
                Slug = category.Slug,
                Id = category.Id,
                SeoData = category.SeoData,
                DateTime = category.CreationDate,
                CategoryChild = category.CategoryChild?.MapChildren() ?? new List<SubCetegoryDTO>() // ✅ جلوگیری از NullReferenceException
            };
        }

        public static List<CetegoryDTO> Map(this List<Domain.CategoryAgg.Category?>? categories)
        {
            var model = new List<CetegoryDTO>();

            if (categories == null) return model; // ✅ جلوگیری از NullReferenceException

            categories.ForEach(category =>
            {
                if (category == null) return; // ✅ جلوگیری از NullReferenceException

                model.Add(new CetegoryDTO()
                {
                    Title = category.Title,
                    Slug = category.Slug,
                    Id = category.Id,
                    SeoData = category.SeoData,
                    DateTime = category.CreationDate,
                    CategoryChild = category.CategoryChild?.MapChildren() ?? new List<SubCetegoryDTO>()
                });
            });

            return model;
        }

        public static List<SubCetegoryDTO> MapChildren(this List<Domain.CategoryAgg.Category?>? children)
        {
            var model = new List<SubCetegoryDTO>();

            if (children == null) return model; // ✅ جلوگیری از NullReferenceException

            children.ForEach(c =>
            {
                if (c == null) return; // ✅ جلوگیری از NullReferenceException

                model.Add(new SubCetegoryDTO()
                {
                    Title = c.Title,
                    Slug = c.Slug,
                    Id = c.Id,
                    SeoData = c.SeoData,
                    DateTime = c.CreationDate,
                    ParentId = c.ParentId ?? 0, // ✅ جلوگیری از مقدار null
                    SubCategoryChild = c.CategoryChild?.MapSecondaryChild() ?? new List<SUBSubCetegoryDTO>()
                });
            });

            return model;
        }

        private static List<SUBSubCetegoryDTO> MapSecondaryChild(this List<Domain.CategoryAgg.Category?>? children)
        {
            var model = new List<SUBSubCetegoryDTO>();

            if (children == null) return model; // ✅ جلوگیری از NullReferenceException

            children.ForEach(c =>
            {
                if (c == null) return; // ✅ جلوگیری از NullReferenceException

                model.Add(new SUBSubCetegoryDTO()
                {
                    Title = c.Title,
                    Slug = c.Slug,
                    Id = c.Id,
                    SeoData = c.SeoData,
                    DateTime = c.CreationDate,
                    ParentId = c.ParentId ?? 0, // ✅ جلوگیری از مقدار null
                });
            });

            return model;
        }
    }
}
