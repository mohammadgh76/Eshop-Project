using Common.Application;
using Shop.Domain.CategoryAgg.CategoryDomainServices;
using Shop.Domain.CategoryAgg.CategoryRepo;

namespace Shop.Application.Category.Edit
{
    public class EditCategoryCommandHandler : IBaseCommandHandler<EditCategoryCommand>
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly ICategoryDomainServices categoryDomainServices;

        public EditCategoryCommandHandler(ICategoryRepository categoryRepository, ICategoryDomainServices categoryDomainServices)
        {
            this.categoryRepository = categoryRepository;
            this.categoryDomainServices = categoryDomainServices;
        }

        public async Task<OperationResult> Handle(EditCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await categoryRepository.GetTracking(request.Id);
            if (category == null)
            {
                return OperationResult.NotFound();
            }

            category.Edit(request.title, request.slug, request.SeoData, categoryDomainServices);
            await categoryRepository.Save();
            return OperationResult.Success();
        }
    }


}
