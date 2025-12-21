using Common.Application;
using Common.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Category.AddChild;
using Shop.Application.Category.Create;
using Shop.Application.Category.Edit;
using Shop.Application.Category.Remove;
using Shop.Presentation.Facade.Category;
using Shop.Query.Category.DTOs;
using Shop.Query.Product.DTOs;
using System.Net;

namespace Shop.Api.Controllers
{

    //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Category_ManageMent)]
    public class CategoryController : ApiController
    {
        private readonly ICategoryFacade categoryFacade;

        public CategoryController(ICategoryFacade categoryFacade)
        {
            this.categoryFacade = categoryFacade;
        }

        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Category_ManageMent)]
        [HttpGet("GetList")]
        public async Task<ApiResult<List<CetegoryDTO>>> GetList()
        {
            var res = await categoryFacade.GetList();
            return QueryResult(res); 
        }

        [HttpPost("CreateCategory")]
        public async Task<ApiResult<long>> CreateCategory(CreateCategoryCommand command)
        {
            var result = await categoryFacade.Create(command);
            var url = Url.Action("CreateCategoryById", "Category", new { id = result.Data }, Request.Scheme);
            return CommandResult(result, url, HttpStatusCode.Created);
        }

        [HttpPut("EditCategory")]
        public async Task<ApiResult> Edit(EditCategoryCommand command)
        {
            var result = await categoryFacade.Edit(command);
            return CommandResult(result);
        }

        [HttpPut("AddChildToCategories")]
        public async Task<ApiResult<long>> AddChildToCategory(AddChildCategoryCommand command)
        {
            var result = await categoryFacade.AddChild(command);
            var url = Url.Action("GetCategoryById", "Category", new { ParentId = result.Data }, Request.Scheme);
            return CommandResult(result, url, HttpStatusCode.Created);
        }

        [HttpDelete("DeleteCategory{Id}")]
        public async Task<ApiResult> DeleteCategory(long Id)
        {
            var res = await categoryFacade.Remove(Id);
            return CommandResult(res);
        }

        [HttpGet("GetCategoryById{id}")]

        public async Task<ApiResult<CetegoryDTO>> GetCategoryById(long id)
        {
            var result = await categoryFacade.GetById(id);
            return QueryResult(result);
        }

        [HttpGet("GetByParentId{id}")]

        public async Task<ApiResult<List<SubCetegoryDTO>>> GetByParentId(long id)
        {
            var res = await categoryFacade.GetByParentId(id);
            return QueryResult(res);
        }
    }
}
