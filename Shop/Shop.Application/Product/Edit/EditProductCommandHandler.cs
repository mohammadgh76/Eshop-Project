using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Microsoft.AspNetCore.Http;
using Shop.Application._Utilities;
using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.ProductRepo;
using Shop.Domain.ProductAgg.ProductServices;

namespace Shop.Application.Product.Edit
{
    public class EditProductCommandHandler : IBaseCommandHandler<EditProductCommand>
    {
        private readonly IProductRepo productRepo;
        private readonly IProductDomainService _productDomainService;
        private readonly ILocalFileService localFileService;
        public EditProductCommandHandler(IProductRepo productRepo, IProductDomainService productDomainService,
            ILocalFileService localFileService)
        {
            this.productRepo = productRepo;
            _productDomainService = productDomainService;
            this.localFileService = localFileService;
        }
        public async Task<OperationResult> Handle(EditProductCommand request, CancellationToken cancellationToken)
        {
            var cuerrentProduct = await productRepo.GetTracking(request.ProductId);
            if (cuerrentProduct == null)
            {
                return OperationResult.NotFound();
            }

            string oldimage = cuerrentProduct.ImageName;
            cuerrentProduct.Edit(request.Title, request.Description,
                request.CategoryId, request.SubCategoryId, request.SubSubCategoryId,request.Slug, request.SeoData, _productDomainService);

            if (request.ImageFile != null)
            {
                string imagename =await localFileService.SaveFileAndGenerateName(request.ImageFile, Directories.ProductImagesLocalAddress);
                 cuerrentProduct.SetImageName(imagename);
            }

            var ProductSpec = new List<ProductSpecification>();
            request.Specifications.ToList().ForEach(specification =>
            {
                ProductSpec.Add(new ProductSpecification(specification.Key, specification.Value));
            });

            cuerrentProduct.SetSpecification(ProductSpec);
            await productRepo.Save();
            RemoveOldImageFile(request.ImageFile, oldimage);
            return OperationResult.Success();

        }

        private void RemoveOldImageFile(IFormFile formFile, string ImageName)
        {
            if (formFile != null)
            {
                localFileService.DeleteFile(Directories.ProductImagesLocalAddress, ImageName);
            }
        }
    }
}
