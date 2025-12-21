using Common.Application;
using Shop.Application.Seller.AddInventory;
using Shop.Application.Seller.Create;
using Shop.Application.Seller.Edit;
using Shop.Application.Seller.EditInventory;
using Shop.Application.User.DeleteAddress;
using Shop.Query.Seller.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.Seller
{
    public interface ISellerFacade
    {
        Task<OperationResult> AddInventory(AddInventoryCommand command);
        Task<OperationResult> Create(CreateSellerCommand command);
        Task<OperationResult> Edit(EditSellerCommand command);
        Task<OperationResult> EditInventory(EditInventoryCommand command);


        Task<SellerDTO> GetSellerDTO(long id);
        Task<SellerFilterResult> GetSellerByFilter(SellerFilterParams @params);
        Task<SellerDTO> GetSellerByUserId(long userId);
        Task<InventoryDTO> GetInventoryById(long inventoryId);
        Task<List<InventoryDTO>> GetInventoryByProductId(long productId);

        Task<List<InventoryDTO>> GetInventories(long SellerId);



    }
}
