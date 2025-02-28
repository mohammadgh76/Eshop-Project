using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.ProductRepo;

namespace Shop.Application.Product.AddImage
{
    internal class AddProductImageCommandHandler : IBaseCommandHandler<AddProductImageCommand>
    {
        private readonly IProductRepo productRepo;
        private readonly ILocalFileService localFileService;
        public AddProductImageCommandHandler(IProductRepo productRepo, ILocalFileService localFileService)
        {
            this.productRepo = productRepo;
            this.localFileService = localFileService;
        }
        public async Task<OperationResult> Handle(AddProductImageCommand request, CancellationToken cancellationToken)
        {
            var product = await productRepo.GetTracking(request.ProductId);
            if (product == null)
            {
                return OperationResult.NotFound();
            }

            var imagname = await localFileService.SaveFileAndGenerateName(request.ImageName, Directories.ProductImagesGallery);
            var productImg = new ProductImages(request.ProductId, imagname, request.Sequence);

            product.AddImages(productImg);
            await productRepo.Save();
            return OperationResult.Success();
        }
    }

}
