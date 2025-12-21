using Common.Application;
using MediatR;
using Shop.Application.Seller.AddInventory;
using Shop.Application.Seller.Create;
using Shop.Application.Seller.Edit;
using Shop.Application.Seller.EditInventory;
using Shop.Domain.SellerAgg;
using Shop.Query.Seller.DTOs;
using Shop.Query.Seller.GetByFilter;
using Shop.Query.Seller.GetById;
using Shop.Query.Seller.GetSellerByUserId;
using Shop.Query.Seller.Invantories.GetById;
using Shop.Query.Seller.Invantories.GetByProductId;
using Shop.Query.Seller.Invantories.GetLists;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Shop.Presentation.Facade.Seller
{
    internal class SellerFacade : ISellerFacade
    {
        private readonly IMediator mediator;

        public SellerFacade(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public Task<OperationResult> AddInventory(AddInventoryCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> Create(CreateSellerCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> Edit(EditSellerCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> EditInventory(EditInventoryCommand command)
        {
            return mediator.Send(command);
        }

        public Task<List<InventoryDTO>> GetInventories(long SellerId)
        {
            return mediator.Send(new GetInventoryListsQuery(SellerId));
        }

        public Task<InventoryDTO> GetInventoryById(long inventoryId)
        {
            return mediator.Send(new GetInventoryByIdQuery(inventoryId));

        }

        public Task<List<InventoryDTO>> GetInventoryByProductId(long productId)
        {
            return mediator.Send(new GetInventoryByProductIdQuery(productId));
        }

        public Task<SellerFilterResult> GetSellerByFilter(SellerFilterParams @params)
        {
            return mediator.Send(new GetSellersByFilter(@params));
        }

        public Task<SellerDTO> GetSellerByUserId(long userId)
        {
            return mediator.Send(new GetSellerByUserIdQuery(userId));
        }

        public Task<SellerDTO> GetSellerDTO(long id)
        {
            return mediator.Send(new GetSellerById(id));

        }
    }
}
