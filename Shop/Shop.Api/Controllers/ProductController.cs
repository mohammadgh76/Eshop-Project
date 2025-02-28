using Common.AspNetCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Product.AddImage;
using Shop.Application.Product.Create;
using Shop.Application.Product.Edit;
using Shop.Application.Product.RemoveImage;
using Shop.Presentation.Facade.Product;
using Shop.Query.Product.DTOs;

namespace Shop.Api.Controllers
{

    public class ProductController : ApiController
    {
        private readonly IProductFacade productFacade;
        public ProductController(IProductFacade productFacade)
        {
            this.productFacade = productFacade;
        }

        [HttpGet("GetProductsByFilter")]
        public async Task<ApiResult<ProductFilterResult>> GetProducts([FromQuery]ProductDataParams productDataParams)
        {
            var res = await productFacade.GetByFilter(productDataParams);
            return QueryResult(res);
        }

        [HttpGet("GetProduct {id}")]
        public async Task<ApiResult<ProductDto>> GetProduct(long id)
        {
            var res = await productFacade.GetById(id);
            return QueryResult(res);
        }

        [HttpGet("GetProductBySlug {Slug}")]
        public async Task<ApiResult<ProductDto>> GetProductBySlug(string Slug)
        {
            var res = await productFacade.GetBySlug(Slug);
            return QueryResult(res);
        }

        [HttpPost("CreateProduct")]
        public async Task<ApiResult> CreateProduct(CreateProductCommand command)
        {
            var res = await productFacade.Create(command);
            return CommandResult(res);
        }

        [HttpPut("EditProduct")]
        public async Task<ApiResult> EditProduct([FromForm] EditProductCommand command)
        {
            var res = await productFacade.Edit(command);
            return CommandResult(res);
        }

        [HttpPost("AddImage")]
        public async Task<ApiResult> AddImage([FromForm] AddProductImageCommand command)
        {
            var res = await productFacade.AddImage(command);
            return CommandResult(res);
        }

        [HttpDelete("RemoveImage")]
        public async Task<ApiResult> RemoveImage(RemoveProductImageCommand command)
        {
            var res = await productFacade.RemoveImages(command);
            return CommandResult(res);
        }



    }
}
