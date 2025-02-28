using Common.Application;
using Shop.Application.Category.AddChild;
using Shop.Application.Category.Create;
using Shop.Application.Category.Edit;
using Shop.Application.Category.Remove;
using Shop.Domain.CategoryAgg;
using Shop.Query.Category.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.Category
{
    public interface ICategoryFacade
    {
        Task<OperationResult> AddChild(AddChildCategoryCommand command);
        Task<OperationResult> Edit(EditCategoryCommand command);
        Task<OperationResult<long>> Create(CreateCategoryCommand command);
        Task<OperationResult> Remove(RemoveCategoryCommand command);
        Task<CetegoryDTO> GetById(long id);
        Task<List<SubCetegoryDTO>> GetByParentId(long ParentId);
        Task<List<CetegoryDTO>> GetList();

    }
}
