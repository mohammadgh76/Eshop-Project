using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.ProductRepo;
using Shop.Domain.ProductAgg.ProductServices;

namespace Shop.Application.Product.Create
{
    public class CreateProductCommandHandler : IBaseCommandHandler<CreateProductCommand>
    {
        private readonly IProductRepo productRepo;
        private readonly IProductDomainService _productDomainService;
        private readonly ILocalFileService localFileService;
        public CreateProductCommandHandler(IProductRepo productRepo, IProductDomainService productDomainService,
            ILocalFileService localFileService)
        {
            this.productRepo = productRepo;
            _productDomainService = productDomainService;
            this.localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var imagename =await localFileService.SaveFileAndGenerateName(request.ImageFile, Directories.ProductImagesLocalAddress);
            var newproduct = new Domain.ProductAgg.Product(request.Title, imagename,
                request.Description,request.CategoryId, request.SubCategoryId, 
                request.SubSubCategoryId, request.Slug, request.SeoData, _productDomainService);

            await productRepo.Add(newproduct);
            var ProductSpec = new List<ProductSpecification>();
            request.Specifications.ToList().ForEach(specification =>
            {
                ProductSpec.Add(new ProductSpecification(specification.Key, specification.Value));
            });

            newproduct.SetSpecification(ProductSpec);
            await productRepo.Save();
            return OperationResult.Success();
        }
    }
}
