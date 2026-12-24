using System;
using Common.Application;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.RevokeAllTokenFamilies;

public class RevokeAllTokenFamiliesCommandHandler : IBaseCommandHandler<RevokeAllTokenFamiliesCommand>
{
    private readonly IUserRepo userRepo;

    public RevokeAllTokenFamiliesCommandHandler(IUserRepo userRepo)
    {
        this.userRepo = userRepo;
    }

    public async Task<OperationResult> Handle(
        RevokeAllTokenFamiliesCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepo.GetTracking(request.UserId);
        if (user is null)
            return OperationResult.NotFound();

        user.RevokeAllTokenFamilies();
        await userRepo.Save();
        return OperationResult.Success();
    }
}
