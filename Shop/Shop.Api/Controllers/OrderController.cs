using Common.Application;
using Common.AspNetCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.ViewModel;
using Shop.Application.Category.AddChild;
using Shop.Application.Category.Create;
using Shop.Application.Category.Edit;
using Shop.Application.Category.Remove;
using Shop.Application.Order.AddItem;
using Shop.Application.Order.CheckOut;
using Shop.Application.Order.DecreaseOrderItemCount;
using Shop.Application.Order.DeletItem;
using Shop.Application.Order.IncreaseOrderItemCounts;
using Shop.Presentation.Facade.Category;
using Shop.Presentation.Facade.Order;
using Shop.Query.Category.DTOs;
using Shop.Query.Order.DTOs;
using System.Net;

namespace Shop.Api.Controllers
{
    //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Panel_Admin)]
    public class OrderController : ApiController
    {
        private readonly IOrderFacade orderFacade;

        public OrderController(IOrderFacade orderFacade)
        {
            this.orderFacade = orderFacade;
        }

        //[HttpGet]
        //public async Task<ApiResult<List<CetegoryDTO>>> GetOrders()
        //{
        //    var res = await orderFacade.GetList();
        //    return QueryResult(res);
        //}
        [HttpGet("{id}")]

        public async Task<ApiResult<OrderDTO>> GetOrderById(long id)
        {
            var res = await orderFacade.GetById(id);
            return QueryResult(res);
        }

        [HttpGet("GetCurrentOrder")]

        public async Task<ApiResult<OrderDTO>> GetCurrentOrder()
        {
            var res = await orderFacade.GetCurrentUserOrderById(User.GetUserId());
            return QueryResult(res);
        }

        [HttpGet("GetOrdersByFilter")]

        public async Task<ApiResult<OrderFilterResult>> GetOrdersByFilter([FromQuery]OrderFilterParams @params)
        {
            var res = await orderFacade.GetByFilter(@params);
            return QueryResult(res);
        }
        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.User_Order_Managment)]
        [HttpPost("AddItem")]
        public async Task<ApiResult> AddItem([FromQuery] AddOrderCommandViewModel viewModel)
        {
            var command = new AddOrderCommand(viewModel.InventoryId, viewModel.Count,
               User.GetUserId());
 
            var result = await orderFacade.AddItem(command);
            return CommandResult(result);
        }

        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.User_Order_Managment)]
        [HttpPost("OrderCheckOut")]
        public async Task<ApiResult> OrderCheckOut(OrderCheckOutCommand command)
        {
            var res = await orderFacade.CheckOut(command);
            return CommandResult(res);
        }

        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.User_Order_Managment)]
        [HttpPost("DecreaseOrderItemCount")]
        public async Task<ApiResult> DecreaseOrderItemCount(DecreaseOrderItemCountCommand command)
        {
            var res = await orderFacade.DecreaseOrderItemCount(command);
            return CommandResult(res);
        }


        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.User_Order_Managment)]
        [HttpPost("IncreaseOrderItemCount")]
        public async Task<ApiResult> IncreaseOrderItemCount(IncreaseOrderItemCountCommand command)
        {
            var res = await orderFacade.IncreaseOrderItemCount(command);
            return CommandResult(res);
        }


        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.User_Order_Managment)]
        [HttpDelete("RemoveOrderItem")]
        public async Task<ApiResult> RemoveItem(RemoveItemCommand command)
        {
            var res = await orderFacade.DeleteItem(command);
            return CommandResult(res);
        }

    }
}
