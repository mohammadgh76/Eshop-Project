using Common.Application;
using Shop.Domain.UserAgg.UserRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.User.ReNewToken
{
    public class ReNewTokenCommand : IBaseCommand
    {
        public long TokenId { get; set; }
        public long UserId { get; set; }


        public ReNewTokenCommand(long tokenId, long userId)
        {
            TokenId = tokenId;
            UserId = userId;
        }
    }

    public class ReNewTokenCommandHandler : IBaseCommandHandler<ReNewTokenCommand>
    {
        private readonly IUserRepo userRepo;

        public ReNewTokenCommandHandler(IUserRepo userRepo)
        {
            this.userRepo = userRepo;
        }

        public async Task<OperationResult> Handle(ReNewTokenCommand request, CancellationToken cancellationToken)
        {
            var result = await userRepo.GetTracking(request.TokenId);
            if (result == null)
            {
                return OperationResult.NotFound();
            }

            result.RemoveToken(request.TokenId);
            await userRepo.Save();
            return OperationResult.Success();
        }
    }
}
