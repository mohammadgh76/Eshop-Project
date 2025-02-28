using Common.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Category.AddChild;
using Shop.Application.Category.Create;
using Shop.Application.Category.Edit;
using Shop.Application.Category.Remove;
using Shop.Presentation.Facade.Category;
using Shop.Query.Category.DTOs;
using Shop.Query.Product.DTOs;

namespace Shop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryFacade categoryFacade;

        public CategoryController(ICategoryFacade categoryFacade)
        {
            this.categoryFacade = categoryFacade;
        }

        [HttpGet]
        public async Task<ActionResult<List<CetegoryDTO>>> Get()
        {
            var res = await categoryFacade.GetList();
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryCommand command)
        {
            var result = await categoryFacade.Create(command);
            if (result.Status == OperationResultStatus.Success)
                return Ok();
            else
                return BadRequest(result.Message);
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
