using Common.AspNetCore;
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
    [CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.PanelAdmin)]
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
            return QueryResult(res);
        }

        [HttpGet("GetSellerByFilter")]
        public async Task<ApiResult<SellerFilterResult>> GetSellerByFilter(SellerFilterParams @params)
        {
            var res = await sellerFacade.GetSellerByFilter(@params);
            return QueryResult(res);
        }
    }
}
