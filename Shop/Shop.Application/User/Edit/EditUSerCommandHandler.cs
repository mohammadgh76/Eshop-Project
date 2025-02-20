using Common.Application;
using Shop.Domain.UserAgg.Services;
using Shop.Domain.UserAgg.UserRepo;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Microsoft.AspNetCore.Http;

namespace Shop.Application.User.Edit
{
    public class EditUSerCommandHandler : IBaseCommandHandler<EditUserCommand>
    {
        private readonly IUserRepo userRepo;
        private readonly IDomainUserService domainUserService;
        ILocalFileService localFileService;
        public EditUSerCommandHandler(IUserRepo userRepo, IDomainUserService domainUserService, ILocalFileService localFileService)
        {
            this.userRepo = userRepo;
            this.domainUserService = domainUserService;
            this.localFileService = localFileService;
        }
        public async Task<OperationResult> Handle(EditUserCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepo.GetTracking(request.UserId);
            if (user == null)
            {
                return OperationResult.NotFound();
            }

            var oldAvatar = user.AvatarName;
            user.Edit(request.Name, request.Family, request.PhoneNumber, request.Email, request.Gender, domainUserService);

            if (request.userAvatar != null)
            {
                string userAvatar = await localFileService.SaveFileAndGenerateName(request.userAvatar, Directories.UserAvatars);
                user.SetAvatarName(userAvatar);
            }

            DeletePrevoisAvatar(request.userAvatar, oldAvatar);

            await userRepo.Save();
            return OperationResult.Success();

        }

        private void DeletePrevoisAvatar(IFormFile formFile, string imagename)
        {
            if (formFile is null || imagename == "avatar.png")
            {
                return;
            }
            localFileService.DeleteFile(Directories.UserAvatars, imagename);
        }
    }
}
