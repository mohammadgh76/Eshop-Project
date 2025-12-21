using Common.Application;
using Shop.Application.Order.AddItem;
using Shop.Application.Order.CheckOut;
using Shop.Application.Order.DecreaseOrderItemCount;
using Shop.Application.Order.IncreaseOrderItemCounts;
using Shop.Application.Product.AddImage;
using Shop.Application.Product.Create;
using Shop.Application.Product.Edit;
using Shop.Application.Product.RemoveImage;
using Shop.Query.Product.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.Product
{
    public interface IProductFacade
    {
        Task<OperationResult> AddImage(AddProductImageCommand command);
        Task<OperationResult> Create(CreateProductCommand command);
        Task<OperationResult> Edit(EditProductCommand command);
        Task<OperationResult> RemoveImages(RemoveProductImageCommand command);

        Task<ProductDto> GetById(long id);
        Task<ProductFilterResult> GetByFilter(ProductDataParams @params);
        Task<ProductShopResult> GetByFilterForShop(ProductShopDataParams @params);

        Task<ProductDto> GetBySlug(string Slug);
        Task<SingleProductDto> GetBySlugForSinglePage(string Slug);


    }
}
