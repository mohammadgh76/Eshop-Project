using Common.Application;
using MediatR;
using Shop.Application.Order.AddItem;
using Shop.Application.Order.CheckOut;
using Shop.Application.Order.DecreaseOrderItemCount;
using Shop.Application.Order.DeletItem;
using Shop.Application.Order.IncreaseOrderItemCounts;
using Shop.Query.Order.DTOs;
using Shop.Query.Order.GetByFilter;
using Shop.Query.Order.GetById;
using Shop.Query.Order.GetOrderByUserId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Shop.Presentation.Facade.Order
{
    internal class OrderFacade : IOrderFacade
    {
        private readonly IMediator mediator;

        public OrderFacade(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public Task<OperationResult> AddItem(AddOrderCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> CheckOut(OrderCheckOutCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> DecreaseOrderItemCount(DecreaseOrderItemCountCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> DeleteItem(RemoveItemCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OrderFilterResult> GetByFilter(OrderFilterParams @params)
        {
            return mediator.Send(new GetOrderByFilterQuery(@params));

        }

        public Task<OrderDTO> GetById(long id)
        {
            return mediator.Send(new GetOrderByIdQuery(id));
            
        }

        public Task<OrderDTO> GetCurrentUserOrderById(long UserId)
        {
            return mediator.Send(new GetOrderByUserIdQuery(UserId));
        }

        public Task<OperationResult> IncreaseOrderItemCount(IncreaseOrderItemCountCommand command)
        {
            return mediator.Send(command);
        }
    }
}
