using Shop.Domain.CategoryAgg;
using Shop.Query.Category.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Category
{
    // This Class used for mapp query data to dto class
    public static class CategoryMapper
    {
        public static CetegoryDTO MapCategory(this Domain.CategoryAgg.Category category)
        {
            return new CetegoryDTO()
            {
                Title = category.Title,
                SeoData = category.SeoData,
                Slug = category.Slug,
                Id = category.Id,
                DateTime = category.CreationDate,
                CategoryChild = category.CategoryChild.MapCategoryChilds()
            };
        }

        public static List<SubCetegoryDTO> MapCategoryChilds( this List<Domain.CategoryAgg.Category> categoryChilds)
        {
            var model = new List<SubCetegoryDTO>();

            categoryChilds.ForEach(c =>
            {
                model.Add(new SubCetegoryDTO()
                {
                    Title = c.Title,
                    SeoData = c.SeoData,
                    Slug = c.Slug,
                    Id = c.Id,
                    ParentId = c.ParentId,
                    DateTime = c.CreationDate,
                    SubCategoryChild = c.CategoryChild.MapSubCategoryChilds()
                });
            });
            return model;

        }

        public static List<SUBSubCetegoryDTO> MapSubCategoryChilds(this List<Domain.CategoryAgg.Category> categoryChilds)
        {
            var model = new List<SUBSubCetegoryDTO>();

            categoryChilds.ForEach(c =>
            {
                model.Add(new SUBSubCetegoryDTO()
                {
                    Title = c.Title,
                    SeoData = c.SeoData,
                    Slug = c.Slug,
                    Id = c.Id,      
                    DateTime = c.CreationDate,
                    ParentId= c.ParentId,
                });
            });
            return model;

        }

        public static List<CetegoryDTO> MapCategoryToDTOList(this List<Domain.CategoryAgg.Category> categoryLists)
        {
            var categorydto = new List<CetegoryDTO>();

            categoryLists.ForEach(category =>
            {
                categorydto.Add( new CetegoryDTO()
                {
                    Title = category.Title,
                    SeoData = category.SeoData,
                    Slug = category.Slug,
                    Id = category.Id,
                    DateTime = category.CreationDate,
                    CategoryChild = category.CategoryChild.MapCategoryChilds()
                });
            });
            
            return categorydto;
        }
    }
}
