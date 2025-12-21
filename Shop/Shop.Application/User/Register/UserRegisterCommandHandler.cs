using Common.Application;
using Common.Application.SecurityUtil;
using Shop.Domain.UserAgg.Services;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.Register
{
    internal class UserRegisterCommandHandler : IBaseCommandHandler<UserRegisterCommand>
    {
        private readonly IUserRepo userRepo;
        private readonly IDomainUserService domainUserService;

        public UserRegisterCommandHandler(IUserRepo userRepo, IDomainUserService domainUserService)
        {
            this.userRepo = userRepo;
            this.domainUserService = domainUserService;
        }

        public async Task<OperationResult> Handle(UserRegisterCommand request, CancellationToken cancellationToken)
        {
            string HashedPass = Sha256Hasher.Hash(request.password);
            var user = Domain.UserAgg.User.RegisterUser(request.email, request.phonnumber, HashedPass, domainUserService);

            await userRepo.Add(user);
            await userRepo.Save();
            return OperationResult.Success();
        }
    }
}
