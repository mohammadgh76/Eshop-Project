using Common.Application;
using MediatR;
using Shop.Application.Product.AddImage;
using Shop.Application.Product.Create;
using Shop.Application.Product.Edit;
using Shop.Application.Product.RemoveImage;
using Shop.Presentation.Facade.Seller;
using Shop.Query.Product.DTOs;
using Shop.Query.Product.GetByFilter;
using Shop.Query.Product.GetById;
using Shop.Query.Product.GetBySlug;
using Shop.Query.Product.GetProductForShop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Shop.Presentation.Facade.Product
{
    internal class ProductFacade : IProductFacade
    {
        private readonly IMediator mediator;
        private readonly ISellerFacade sellerFacade;


        public ProductFacade(IMediator mediator, ISellerFacade sellerFacade)
        {
            this.mediator = mediator;
            this.sellerFacade = sellerFacade;
        }

        public Task<OperationResult> AddImage(AddProductImageCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> Create(CreateProductCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> Edit(EditProductCommand command)
        {
            return mediator.Send(command);
        }

        public Task<ProductFilterResult> GetByFilter(ProductDataParams @params)
        {
            return mediator.Send(new GetProductByFilter(@params));

        }

        public Task<ProductShopResult> GetByFilterForShop(ProductShopDataParams @params)
        {
            return mediator.Send(new GetProductForShopQuery(@params));  
        }

        public Task<ProductDto> GetById(long id)
        {
            return mediator.Send(new GetProductById(id));

        }

        public Task<ProductDto> GetBySlug(string Slug)
        {
            return mediator.Send(new GetProductBySlug(Slug));

        }

        public async Task<SingleProductDto> GetBySlugForSinglePage(string Slug)
        {
            var product = await mediator.Send(new GetProductBySlug(Slug));
            if (product == null)
                return null;

            var inventories = await sellerFacade.GetInventoryByProductId(product.Id);

         return new SingleProductDto()
            {
                Inventories = inventories,
                ProductDto = product
            };

        }

        public Task<OperationResult> RemoveImages(RemoveProductImageCommand command)
        {
            return mediator.Send(command);
        }
    }
}
