using Common.Application;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.RotateToken
{
    public sealed class RotateTokenCommandHandler : IBaseCommandHandler<RotateTokenCommand>
    {
        private readonly IUserRepo userRepo;

        public RotateTokenCommandHandler(IUserRepo userRepo)
        {
            this.userRepo = userRepo;
        }

        public async Task<OperationResult> Handle(
            RotateTokenCommand request,
            CancellationToken cancellationToken)
        {
            var user = await userRepo.GetTracking(request.UserId);
            if (user == null)
            {
                return OperationResult.NotFound();
            }

            try
            {
                user.ReplaceToken(
                    request.CurrentTokenId,
                    request.AccessTokenHash,
                    request.RefreshTokenHash,
                    request.RefreshTokenExpiresAt,
                    request.AccessTokenExpiresAt,
                    request.Device);

                await userRepo.Save();
                return OperationResult.Success();
            }
            catch (Common.Domain.Exceptions.ConcurrencyConflictException)
            {
                // A parallel request has already changed the current token row.
                // The failed SaveChanges leaves stale entities tracked, so clear them
                // before loading the committed state and revoking this token family.
                userRepo.ClearTracking();
                var currentUser = await userRepo.GetTracking(request.UserId);
                if (currentUser == null)
                    return OperationResult.NotFound();

                try
                {
                    currentUser.RevokeTokenFamilyForToken(request.CurrentTokenId);
                    await userRepo.Save();
                }
                catch (Common.Domain.Exceptions.InvalidDomainDataException)
                {
                    return OperationResult.Error("توکن هم‌زمان مصرف شده و نشست قابل بازیابی نیست.");
                }

                return OperationResult.Error("درخواست Refresh هم‌زمان شناسایی شد؛ خانواده نشست باطل شد.");
            }
            catch (Common.Domain.Exceptions.InvalidDomainDataException)
            {
                // The token may already be consumed even when the second request
                // loads the aggregate after the first request has committed. This
                // path does not raise a row-version conflict, so revoke the family
                // explicitly instead of merely rejecting the request.
                try
                {
                    user.RevokeTokenFamilyForToken(request.CurrentTokenId);
                    await userRepo.Save();
                    return OperationResult.Error("استفاده مجدد از Refresh Token شناسایی شد؛ خانواده نشست باطل شد.");
                }
                catch (Common.Domain.Exceptions.InvalidDomainDataException)
                {
                    return OperationResult.Error("توکن معتبر نیست.");
                }
                catch (Common.Domain.Exceptions.ConcurrencyConflictException)
                {
                    return OperationResult.Error("وضعیت نشست هم‌زمان تغییر کرده است؛ ورود مجدد لازم است.");
                }
            }
        }
    }
}
