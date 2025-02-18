using Common.Application;
using Shop.Domain.CategoryAgg.CategoryDomainServices;
using Shop.Domain.CategoryAgg.CategoryRepo;

namespace Shop.Application.Category.AddChild
{
    public class AddChildCategoryCommandHandler : IBaseCommandHandler<AddChildCategoryCommand>
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly ICategoryDomainServices categoryDomainServices;

        public AddChildCategoryCommandHandler(ICategoryRepository categoryRepository, ICategoryDomainServices categoryDomainServices)
        {
            this.categoryRepository = categoryRepository;
            this.categoryDomainServices = categoryDomainServices;
        }

        public async Task<OperationResult> Handle(AddChildCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await categoryRepository.GetTracking(request.PrentId);
            if (category == null)
            {
                return OperationResult.NotFound();
            }

            category.AddChild(request.title, request.slug, request.SeoData, categoryDomainServices);
            await categoryRepository.Save();
            return OperationResult.Success();
        }
    }
}
