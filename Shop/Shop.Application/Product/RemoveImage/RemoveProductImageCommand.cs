using Common.Application;
using Microsoft.AspNetCore.Http;

namespace Shop.Application.Product.RemoveImage
{
    public class RemoveProductImageCommand : IBaseCommand
    {
        public RemoveProductImageCommand(long imageId, long productId)
        {
            ImageId = imageId;
            ProductId = productId;
        }

        public long ImageId { get; private set; }
        public long ProductId { get; private set; }

    }



}
