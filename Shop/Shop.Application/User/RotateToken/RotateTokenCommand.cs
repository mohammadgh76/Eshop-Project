using Common.Application;

namespace Shop.Application.User.RotateToken
{
    public sealed class RotateTokenCommand : IBaseCommand
    {
        public long UserId { get; init; }
        public long CurrentTokenId { get; init; }
        public string AccessTokenHash { get; init; } = string.Empty;
        public string RefreshTokenHash { get; init; } = string.Empty;
        public DateTime AccessTokenExpiresAt { get; init; }
        public DateTime RefreshTokenExpiresAt { get; init; }
        public string Device { get; init; } = string.Empty;

        public RotateTokenCommand(
            long userId,
            long currentTokenId,
            string accessTokenHash,
            string refreshTokenHash,
            DateTime accessTokenExpiresAt,
            DateTime refreshTokenExpiresAt,
            string device)
        {
            UserId = userId;
            CurrentTokenId = currentTokenId;
            AccessTokenHash = accessTokenHash;
            RefreshTokenHash = refreshTokenHash;
            AccessTokenExpiresAt = accessTokenExpiresAt;
            RefreshTokenExpiresAt = refreshTokenExpiresAt;
            Device = device;
        }
    }
}
