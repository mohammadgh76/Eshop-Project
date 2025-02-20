using Common.Application;
using Shop.Domain.UserAgg;
using Shop.Domain.UserAgg.Services;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.AddAddress
{
    public class AddAddressCommandHanlder : IBaseCommandHandler<AddAddressCommand>
    {
        private readonly IUserRepo userRepo;
        private readonly IDomainUserService domainUserService;
        public AddAddressCommandHanlder(IUserRepo userRepo, IDomainUserService domainUserService)
        {
            this.userRepo = userRepo;
            this.domainUserService = domainUserService;
        }
        public async Task<OperationResult> Handle(AddAddressCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepo.GetTracking(request.UserId);
            var newaddres = new UserAddress(request.Shire, request.City, request.PostalCode, request.PostalAddress,
                request.PhoneNumber, request.Name, request.Family, request.NationalCode);

            user.AddAddress(newaddres);

            await userRepo.Save();
           return OperationResult.Success();
            
        }
    }


}
