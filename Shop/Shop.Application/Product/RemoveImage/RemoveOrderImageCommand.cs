using Common.Application;
using Microsoft.AspNetCore.Http;

namespace Shop.Application.Product.RemoveImage
{
    public class RemoveOrderImageCommand : IBaseCommand
    {
        public RemoveOrderImageCommand(long imageId, long productId)
        {
            ImageId = imageId;
            ProductId = productId;
        }

        public long ImageId { get; private set; }
        public long ProductId { get; private set; }

    }



}
