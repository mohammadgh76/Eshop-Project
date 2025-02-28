using Common.Application;
using MediatR;
using Shop.Application.Product.AddImage;
using Shop.Application.Product.Create;
using Shop.Application.Product.Edit;
using Shop.Application.Product.RemoveImage;
using Shop.Query.Product.DTOs;
using Shop.Query.Product.GetByFilter;
using Shop.Query.Product.GetById;
using Shop.Query.Product.GetBySlug;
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

        public ProductFacade(IMediator mediator)
        {
            this.mediator = mediator;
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

        public Task<ProductDto> GetById(long id)
        {
            return mediator.Send(new GetProductById(id));

        }

        public Task<ProductDto> GetBySlug(string Slug)
        {
            return mediator.Send(new GetProductBySlug(Slug));

        }

        public Task<OperationResult> RemoveImages(RemoveProductImageCommand command)
        {
            return mediator.Send(command);
        }
    }
}
