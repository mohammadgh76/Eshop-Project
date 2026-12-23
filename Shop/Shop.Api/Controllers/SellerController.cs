using Common.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Seller.AddInventory;
using Shop.Application.Seller.Create;
using Shop.Application.Seller.Edit;
using Shop.Application.Seller.EditInventory;
using Shop.Presentation.Facade.Seller;
using Shop.Query.Seller.DTOs;

namespace Shop.Api.Controllers
{
    //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Panel_Admin)]
    //[Authorize]
    public class SellerController : ApiController
    {
        private readonly ISellerFacade sellerFacade;
        public SellerController(ISellerFacade sellerFacade)
        {
            this.sellerFacade = sellerFacade;
        }

        [HttpPost("CreateSeller")]
        public async Task<ApiResult> CreateSeller(CreateSellerCommand command)
        {
            if (User.Identity.IsAuthenticated == false)
            {
                return new ApiResult()
                {
                    IsSuccess = false,
                    MetaData = new MetaData()
                    {
                        AppStatusCode = AppStatusCode.UnAuthorized,
                        Message = "برای ثبت نام فروشگاه باید وارد سایت شوید"
                    }
                };
            }
            var result = await sellerFacade.GetSellerByUserId(User.GetUserId());
            if(result != null)
            {
                return new ApiResult()
                {
                    IsSuccess = false,
                    MetaData = new MetaData()
                    {
                        AppStatusCode = AppStatusCode.UnAuthorized,
                        Message = "شما پیش از این فروشگاه تعریف کرده اید!"
                    }
                };
            }
            command.UserId = User.GetUserId();
            var res = await sellerFacade.Create(command);
            return CommandResult(res);
        }

        [HttpPost("EditSeller")]
        public async Task<ApiResult> EditSeller(EditSellerCommand command)
        {
            var res = await sellerFacade.Edit(command);
            return CommandResult(res);
        }

        [HttpPost("AddInventory")]
        public async Task<ApiResult> AddInventory(AddInventoryCommand command)
        {
            var res = await sellerFacade.AddInventory(command);
            return CommandResult(res);
        }

        [HttpPost("EditInventory")]
        public async Task<ApiResult> EditInventory(EditInventoryCommand command)
        {
            var res = await sellerFacade.EditInventory(command);
            return CommandResult(res);
        }

        [HttpGet("{id}")]
        public async Task<ApiResult<SellerDTO>> GetSellerById(long id)
        {
            var res = await sellerFacade.GetSellerDTO(id);
            res.UserId = User.GetUserId();
            return QueryResult(res);
        }

        [HttpGet("current")]
        public async Task<ApiResult<SellerDTO>> GetCurrent()
        {
            var res = await sellerFacade.GetSellerByUserId(User.GetUserId());
            return QueryResult(res);
        }

        [HttpGet("GetInventoryById{id}")]
        public async Task<ApiResult<InventoryDTO>> GetInventoryById(long id)
        {
            var res = await sellerFacade.GetInventoryById(id);
            return QueryResult(res);
        }

        [HttpGet("GetSellerByFilter")]
        public async Task<ApiResult<SellerFilterResult>> GetSellerByFilter([FromQuery] SellerFilterParams @params)
        {
            var res = await sellerFacade.GetSellerByFilter(@params);
            return QueryResult(res);
        }

        [HttpGet("GetInventories")]
        public async Task<ApiResult<List<InventoryDTO>>> GetInventories()
        {
            var user = User.GetUserId();
            var userSeller = await  sellerFacade.GetSellerByUserId(user);
            if (userSeller == null)
            {
                var result = new ApiResult<List<InventoryDTO>>()
                {
                     Data = new List<InventoryDTO>(),
                      IsSuccess = false,
                       MetaData = new MetaData()
                       {
                           AppStatusCode = AppStatusCode.ServerError,
                            Message = "User have not any Seller"
                       }
                };

                return result;
            }
            //var seller = await sellerFacade.GetSellerDTO(userSeller.Id);
            var res = await sellerFacade.GetInventories(userSeller.Id);
            return QueryResult(res);
        }
    }
}
