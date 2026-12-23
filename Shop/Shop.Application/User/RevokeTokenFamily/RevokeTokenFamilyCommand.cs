using Common.Application;

namespace Shop.Application.User.RevokeTokenFamily
{
    public sealed class RevokeTokenFamilyCommand : IBaseCommand
    {
        public long UserId { get; }
        public Guid TokenFamilyId { get; }
        public RevokeTokenFamilyCommand(long userId, Guid tokenFamilyId)
        {
            UserId = userId;
            TokenFamilyId = tokenFamilyId;
        }
    }
}
