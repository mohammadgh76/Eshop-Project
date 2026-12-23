using Common.Application;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.RevokeTokenFamily
{
    public sealed class RevokeTokenFamilyCommandHandler : IBaseCommandHandler<RevokeTokenFamilyCommand>
    {
        private readonly IUserRepo userRepo;
        public RevokeTokenFamilyCommandHandler(IUserRepo userRepo) => this.userRepo = userRepo;

        public async Task<OperationResult> Handle(RevokeTokenFamilyCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepo.GetTracking(request.UserId);
            if (user == null) return OperationResult.NotFound();
            user.RevokeTokenFamily(request.TokenFamilyId);
            await userRepo.Save();
            return OperationResult.Success();
        }
    }
}
