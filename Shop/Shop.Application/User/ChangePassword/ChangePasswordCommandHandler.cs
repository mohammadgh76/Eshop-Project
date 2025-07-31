using Common.Application;
using Common.Application.SecurityUtil;
using Shop.Domain.UserAgg.UserRepo;

namespace Shop.Application.User.ChangePassword
{
    public class ChangePasswordCommandHandler : IBaseCommandHandler<ChangePasswordCommand>
    {
        private readonly  IUserRepo userRepo;

        public ChangePasswordCommandHandler(IUserRepo userRepo)
        {
            this.userRepo = userRepo;
        }

        public async Task<OperationResult> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepo.GetTracking(request.UserId);

            if (user == null)
            {
                return OperationResult.NotFound("کاربری با مشخصات زیر یافت نشد");
            }
            var currentHashPassword = Sha256Hasher.Hash(request.CurrentPassword);

            if (user.Password != currentHashPassword)
            {
                return OperationResult.Error("کلمه عبور قبلی صحیح نیست");
            }

            var newHashPassword = Sha256Hasher.Hash(request.Password);

            user.ChangePassword(newHashPassword);
            await userRepo.Save();

            return OperationResult.Success();

        }
    }

}
