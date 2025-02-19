using Common.Application;
using Shop.Domain.SellerAgg;
using Shop.Domain.SellerAgg.SellerDomainServices;
using Shop.Domain.SellerAgg.SellerRepo;

namespace Shop.Application.Seller.Create
{
    internal class CreateSellerCommandHandler : IBaseCommandHandler<CreateSellerCommand>
    {
        private readonly ISellerRepo sellerRepo;
        private readonly ISellerDomainService service;

        public CreateSellerCommandHandler(ISellerRepo sellerRepo)
        {
            this.sellerRepo = sellerRepo;
        }

        public async Task<OperationResult> Handle(CreateSellerCommand request, CancellationToken cancellationToken)
        {
            var seller = new Domain.SellerAgg.Seller(request.UserId,request.ShopName, request.NationalCode, service);

            await sellerRepo.Add(seller);
            await sellerRepo.Save();
            return OperationResult.Success();
        }
    }
}
