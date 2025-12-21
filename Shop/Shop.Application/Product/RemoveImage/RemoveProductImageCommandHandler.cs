using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.ProductRepo;

namespace Shop.Application.Product.RemoveImage
{
    internal class RemoveProductImageCommandHandler : IBaseCommandHandler<RemoveProductImageCommand>
    {
        private readonly IProductRepo productRepo;
        private readonly ILocalFileService localFileService;
        public RemoveProductImageCommandHandler(IProductRepo productRepo, ILocalFileService localFileService)
        {
            this.productRepo = productRepo;
            this.localFileService = localFileService;
        }
        public async Task<OperationResult> Handle(RemoveProductImageCommand request, CancellationToken cancellationToken)
        {
            var product = await productRepo.GetTracking(request.ProductId);
            if (product == null)
            {
                return OperationResult.NotFound();
            }

            string name = product.RemoveImages(request.ImageId);
            await productRepo.Save();
            localFileService.DeleteFile(Directories.ProductImagesLocalAddress, name);

            return OperationResult.Success();
        }
    }

}
