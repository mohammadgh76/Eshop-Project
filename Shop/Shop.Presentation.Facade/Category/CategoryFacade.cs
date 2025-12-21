using Common.Application;
using MediatR;
using Shop.Application.Category.AddChild;
using Shop.Application.Category.Create;
using Shop.Application.Category.Edit;
using Shop.Application.Category.Remove;
using Shop.Query.Category.DTOs;
using Shop.Query.Category.GetById;
using Shop.Query.Category.GetByParentId;
using Shop.Query.Category.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.Category
{
    internal class CategoryFacade : ICategoryFacade
    {
        private readonly IMediator mediator;

        public CategoryFacade(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public Task<OperationResult<long>> AddChild(AddChildCategoryCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult<long>> Create(CreateCategoryCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> Edit(EditCategoryCommand command)
        {
            return mediator.Send(command);
        }

        public Task<CetegoryDTO> GetById(long id)
        {
            return mediator.Send(new GetCategoryByIdQuery(id));
            
        }

        public Task<List<CetegoryDTO>> GetList()
        {
            return mediator.Send(new GetCategoryListQuery());
        }

        public Task<List<SubCetegoryDTO>> GetByParentId(long ParentId)
        {
            return mediator.Send(new GetCategotyByParentId(ParentId));
        }

        public Task<OperationResult> Remove(long Id)
        {
            return mediator.Send(new RemoveCategoryCommand(Id));
        }
    }


}
