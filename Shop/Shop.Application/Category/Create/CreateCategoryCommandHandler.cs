using Common.Application;
using Shop.Domain.CategoryAgg.CategoryDomainServices;
using Shop.Domain.CategoryAgg.CategoryRepo;

namespace Shop.Application.Category.Create
{
    public class CreateCategoryCommandHandler : IBaseCommandHandler<CreateCategoryCommand, long>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICategoryDomainServices _categoryDomainServices;

        public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, 
            ICategoryDomainServices categoryDomainServices)
        {
            _categoryRepository = categoryRepository;
            _categoryDomainServices = categoryDomainServices;
        }
        public async Task<OperationResult<long>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = new Shop.Domain.CategoryAgg.Category(request.title, request.slug, request.SeoData, _categoryDomainServices);
            await _categoryRepository.Add(category);
           await _categoryRepository.Save();

            return OperationResult<long>.Success(category.Id);

        }
    }
}
