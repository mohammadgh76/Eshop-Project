using Common.Application;
using Shop.Domain.CategoryAgg.CategoryRepo;

namespace Shop.Application.Category.Remove
{
    public class RemoveCategoryCommandHandler : IBaseCommandHandler<RemoveCategoryCommand>
    {
        private readonly ICategoryRepository categoryRepository;

        public RemoveCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }

        public async Task<OperationResult> Handle(RemoveCategoryCommand request, CancellationToken cancellationToken)
        {
            var res =await categoryRepository.Remove(request.CategoryId);
            if (res == false)
            {
                return OperationResult.Error("این دسته بندی را نمیتوان حذف کرد");
            }
            return OperationResult.Success();
        }
    }
}
