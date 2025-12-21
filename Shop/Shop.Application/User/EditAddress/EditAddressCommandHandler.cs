using Common.Application;
using Shop.Domain.UserAgg;
using Shop.Domain.UserAgg.Services;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.EditAddress
{
    internal class EditAddressCommandHandler : IBaseCommandHandler<EditAddressCommand>
    {
        private readonly IUserRepo userRepo;
        private readonly IDomainUserService domainUserService;
        public EditAddressCommandHandler(IUserRepo userRepo, IDomainUserService domainUserService)
        {
            this.userRepo = userRepo;
            this.domainUserService = domainUserService;
        }
        public async Task<OperationResult> Handle(EditAddressCommand request, CancellationToken cancellationToken)
        {
            var currentuser = await userRepo.GetTracking(request.UserId);
            if (currentuser.Addresses == null)
            {
                return OperationResult.NotFound();
            }

            var newAddresses = new UserAddress(request.Shire, request.City, request.PostalCode, request.PostalAddress,
                request.PhoneNumber, request.Name, request.Family, request.NationalCode);

            currentuser.EditAddress(newAddresses, request.AddressId);

            await userRepo.Save();
            return OperationResult.Success();
        }
    }
}
