using Common.Application;
using Shop.Domain.UserAgg;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.ChargeWallet
{
    internal class ChargeUserWalletCommandHandler : IBaseCommandHandler<ChargeUserWalletCommand>
    {
        private readonly IUserRepo userRepo;

        public ChargeUserWalletCommandHandler(IUserRepo userRepo)
        {
            this.userRepo = userRepo;
        }

        public async Task<OperationResult> Handle(ChargeUserWalletCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepo.GetTracking(request.UserId);
            if (user == null)
            {
                return OperationResult.Success();
            }

            var Wallet = new Wallet(request.Price, request.Desciption, request.IsFinally, request.Type);

            user.ChargeWallet(Wallet);
            await userRepo.Save();
            return OperationResult.Success();
        }
    }

}
