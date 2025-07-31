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

    [CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Category_ManageMent)]
    public class CategoryController : ApiController
    {
        private readonly ICategoryFacade categoryFacade;

        public CategoryController(ICategoryFacade categoryFacade)
        {
            this.categoryFacade = categoryFacade;
        }

        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Category_ManageMent)]
        [HttpGet]
        public async Task<ApiResult<List<CetegoryDTO>>> Get()
        {
            var res = await categoryFacade.GetList();
            return QueryResult(res); 
        }

        [HttpPost]
        public async Task<ApiResult<long>> CreateCategory(CreateCategoryCommand command)
        {
            var result = await categoryFacade.Create(command);
            var url = Url.Action("CreateCategoryById", "Category", new { id = result.Data }, Request.Scheme);
            return CommandResult(result, url, HttpStatusCode.Created);
        }

        [HttpPut("EditCategory")]
        public async Task<IActionResult> Edit(EditCategoryCommand command)
        {
            var res = await categoryFacade.Edit(command);
            if (res.Status == OperationResultStatus.Success)
            {
                return Ok();
            }
            return BadRequest(res.Message);
        }

        [HttpPut("AddChildToCategories")]
        public async Task<IActionResult> AddChildToCategory(AddChildCategoryCommand command)
        {
            var res = await categoryFacade.AddChild(command);
            if (res.Status == OperationResultStatus.Success)
            {
                return Ok();
            }
            return BadRequest(res.Message);
        }

        [HttpDelete("DeleteCategory")]
        public async Task<IActionResult> DeleteCategory(RemoveCategoryCommand command)
        {
            var res = await categoryFacade.Remove(command);
            if (res.Status == OperationResultStatus.Success)
            {
                return Ok();
            }
            return BadRequest(res.Message);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<CetegoryDTO>> GetCategoryById(long id)
        {
            var res = await categoryFacade.GetById(id);
            if (res == null)
            {
                return BadRequest();
            }
            return Ok(res);
        }

        [HttpGet("GetByParentId{id}")]

        public async Task<ActionResult<SubCetegoryDTO>> GetCategoryByParentId(long id)
        {
            var res = await categoryFacade.GetByParentId(id);
            if (res == null)
            {
                return BadRequest();
            }
            return Ok(res);
        }
    }
}
