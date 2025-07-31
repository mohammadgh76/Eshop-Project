using Common.Application;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.AddToken
{
    public class AddTokenCommandHandler : IBaseCommandHandler<AddTokenCommand>
    {
        private readonly IUserRepo userRepo;

        public AddTokenCommandHandler(IUserRepo userRepo)
        {
            this.userRepo = userRepo;
        }

        public async Task<OperationResult> Handle(AddTokenCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepo.GetTracking(request.UserID);
            user.AddToken(request.JwtHashedToken, request.JwtHashedTokenRefreshToken, request.RefreshTokenExpireDate,
                request.JwtTokenExpireDate, request.Device);
            await userRepo.Save();
            return OperationResult.Success();
        }
    }

}
