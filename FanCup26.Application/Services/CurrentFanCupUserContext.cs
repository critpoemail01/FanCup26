using FanCup26.Application.Contracts;

namespace FanCup26.Application.Services;

public sealed class CurrentFanCupUserContext : ICurrentFanCupUserContext
{
    public Guid? UserId { get; private set; }

    public void SignIn(Guid userId)
    {
        UserId = userId;
    }

    public void SignOut()
    {
        UserId = null;
    }
}
