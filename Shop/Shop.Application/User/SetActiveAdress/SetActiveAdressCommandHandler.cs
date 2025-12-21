using Common.Application;
using Shop.Domain.UserAgg.Services;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.SetActiveAdress
{
    public class SetActiveAdressCommandHandler : IBaseCommandHandler<SetActiveAdressCommand>
    {
        private readonly IUserRepo userRepo;
        private readonly IDomainUserService domainUserService;

        public SetActiveAdressCommandHandler(IUserRepo userRepo, IDomainUserService domainUserService)
        {
            this.userRepo = userRepo;
            this.domainUserService = domainUserService;
        }
        public async Task<OperationResult> Handle(SetActiveAdressCommand request, CancellationToken cancellationToken)
        {
            var res = await userRepo.GetTracking(request.UserId);
            if (res == null)
            {
                return OperationResult.Error("NotFound");
            }
            
            res.SetActiveAddresses(request.UserId, request.adressId);
            await userRepo.Save();
            return OperationResult.Success();
            
        }
    }
}
