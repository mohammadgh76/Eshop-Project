using Common.Application;
using Shop.Domain.UserAgg.UserRepo;
using Shop.Domain.UserAgg.Services;
using Common.Application.SecurityUtil;

namespace Shop.Application.User.Create
{
    internal class CreateUserCommandHandler : IBaseCommandHandler<CreateUserCommand>
    {
        private readonly IUserRepo userRepo;
        private readonly IDomainUserService domainUserService;
        public CreateUserCommandHandler(IUserRepo userRepo, IDomainUserService domainUserService)
        {
            this.userRepo = userRepo;
            this.domainUserService = domainUserService;
        }

        public async Task<OperationResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            string HashedPass = PasswordHelper.EncodePasswordMd5(request.Password);
            var user = new Domain.UserAgg.User(
                request.Name, request.Family, 
                request.PhoneNumber, request.Email
                ,HashedPass, request.Gender,domainUserService);

            await userRepo.Add(user);
            await userRepo.Save();
            return OperationResult.Success();
        }
    }


}
