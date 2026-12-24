using System;
using Common.Application;

namespace Shop.Application.User.RevokeAllTokenFamilies;

public class RevokeAllTokenFamiliesCommand : IBaseCommand
{
    public long UserId { get; }

    public RevokeAllTokenFamiliesCommand(long userId) => UserId = userId;
}
