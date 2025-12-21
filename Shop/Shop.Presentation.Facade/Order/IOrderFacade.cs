using Common.Application;
using Shop.Application.Order.AddItem;
using Shop.Application.Order.CheckOut;
using Shop.Application.Order.DecreaseOrderItemCount;
using Shop.Application.Order.DeletItem;
using Shop.Application.Order.IncreaseOrderItemCounts;
using Shop.Query.Order.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.Order
{
    public interface IOrderFacade 
    {
        Task<OperationResult> AddItem(AddOrderCommand command);
        Task<OperationResult> CheckOut(OrderCheckOutCommand command);
        Task<OperationResult> DecreaseOrderItemCount(DecreaseOrderItemCountCommand command);
        Task<OperationResult> DeleteItem(RemoveItemCommand command);
        Task<OperationResult> IncreaseOrderItemCount(IncreaseOrderItemCountCommand command);

        Task<OrderDTO> GetById(long id);
        Task<OrderFilterResult> GetByFilter(OrderFilterParams @params);
        Task<OrderDTO> GetCurrentUserOrderById(long UserId);


    }
}
