using Common.Application;
using Shop.Domain.UserAgg.Services;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.DeleteAddress
{
    internal class DeleteAdressCommandHandler : IBaseCommandHandler<DeleteAdressCommand>
    {
        private readonly IUserRepo userRepo;
        private readonly IDomainUserService domainUserService;

        public DeleteAdressCommandHandler(IUserRepo userRepo, IDomainUserService domainUserService)
        {
            this.userRepo = userRepo;
            this.domainUserService = domainUserService;
        }

        public async Task<OperationResult> Handle(DeleteAdressCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepo.GetTracking(request.UserId);
            if (user == null)
            {
                return OperationResult.Success();
            }

            user.DeleteAddress(request.AdrresId);
            await userRepo.Save();
            return OperationResult.Success();
        }
    }
}
