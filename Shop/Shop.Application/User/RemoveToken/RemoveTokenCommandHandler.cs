using Common.Application;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.RemoveToken
{
    public class RemoveTokenCommandHandler : IBaseCommandHandler<RemoveTokenCommand, string>
    {
        private readonly IUserRepo userRepo;

        public RemoveTokenCommandHandler(IUserRepo userRepo)
        {
            this.userRepo = userRepo;
        }

        public async Task<OperationResult<string>> Handle(RemoveTokenCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepo.GetAsync(request.UserId);
            if (user == null)
            {
                return OperationResult<string>.NotFound();
            }

            var token =  user.RemoveToken(request.TokenId);
            await userRepo.Save();
            return OperationResult<string>.Success(token);

        }
    }
}
