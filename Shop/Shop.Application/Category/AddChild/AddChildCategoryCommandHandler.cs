using Common.Application;
using Shop.Domain.CategoryAgg.CategoryDomainServices;
using Shop.Domain.CategoryAgg.CategoryRepo;

namespace Shop.Application.Category.AddChild
{
    public class AddChildCategoryCommandHandler : IBaseCommandHandler<AddChildCategoryCommand, long>
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly ICategoryDomainServices categoryDomainServices;

        public AddChildCategoryCommandHandler(ICategoryRepository categoryRepository, ICategoryDomainServices categoryDomainServices)
        {
            this.categoryRepository = categoryRepository;
            this.categoryDomainServices = categoryDomainServices;
        }

        public async Task<OperationResult<long>> Handle(AddChildCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await categoryRepository.GetTracking(request.ParentId);
            if (category == null)
            {
                return OperationResult<long>.NotFound();
            }

            category.AddChild(request.title, request.slug, request.SeoData, categoryDomainServices);
            await categoryRepository.Save();
            return OperationResult<long>.Success(category.Id);
        }
    }
}
