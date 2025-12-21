using Common.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.ViewModel.Products;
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
        public async Task<ApiResult<ProductFilterResult>> GetProducts([FromQuery] ProductDataParams productDataParams)
        {
            var res = await productFacade.GetByFilter(productDataParams);
            return QueryResult(res);
        }

        [HttpGet("GetProductsByFilterForShop")]
        public async Task<ApiResult<ProductShopResult>> GetProductsByFilterForShop([FromQuery] ProductShopDataParams productDataParams)
        {
            var res = await productFacade.GetByFilterForShop(productDataParams);
            return QueryResult(res);
        }

        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Panel_Admin)]
        [HttpGet("GetProduct{id}")]
        public async Task<ApiResult<ProductDto>> GetProduct(long id)
        {
            var res = await productFacade.GetById(id);
            return QueryResult(res);
        }

        [HttpGet("bySlug/{slug}")]
        public async Task<ApiResult<ProductDto?>> GetProductBySlug(string slug)
        {
            var product = await productFacade.GetBySlug(slug);
            return QueryResult(product);
        }

        [HttpGet("single/{slug}")]
        public async Task<ApiResult<SingleProductDto?>> GetProductBySlugForSinglePage(string slug)
        {
            var product = await productFacade.GetBySlugForSinglePage(slug);
            return QueryResult(product);
        }
        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Panel_Admin)]
        [HttpPost("CreateProduct")]
        public async Task<ApiResult> CreateProduct([FromForm] CreateProductViewModel command)
        {
            var result = await productFacade.Create(new CreateProductCommand()
            {
                SeoData = command.SeoData.Map(),
                CategoryId = command.CategoryId,
                Description = command.Description,
                ImageFile = command.ImageFile,
                SecondarySubCategoryId = command.SecondarySubCategoryId,
                Slug = command.Slug,
                Specifications = command.GetSpecification(),
                SubCategoryId = command.SubCategoryId,
                Title = command.Title
            });
            return CommandResult(result);
        }

        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Panel_Admin)]
        [HttpPut("EditProduct")]
        public async Task<ApiResult> EditProduct([FromForm] EditProductViewModel command)
        {
            var result = await productFacade.Edit(new EditProductCommand
                (
                command.Title, 
                command.ImageFile,
                command.Description, 
                command.CategoryId, 
                command.SubCategoryId, 
                command.SecondarySubCategoryId, 
                command.Slug, 
                command.SeoData.Map(),
                command.GetSpecification(),
                command.ProductId));

            return CommandResult(result);
        }

        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Panel_Admin)]
        [HttpPost("AddImage")]
        public async Task<ApiResult> AddImage([FromForm] AddProductImageCommand command)
        {
            var res = await productFacade.AddImage(command);
            return CommandResult(res);
        }
        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Panel_Admin)]
        [HttpDelete("RemoveImage")]
        public async Task<ApiResult> RemoveImage(RemoveProductImageCommand command)
        {
            var res = await productFacade.RemoveImages(command);
            return CommandResult(res);
        }



    }
}
