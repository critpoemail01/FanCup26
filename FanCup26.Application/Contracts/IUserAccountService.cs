namespace FanCup26.Application.Contracts;

public interface IUserAccountService
{
    Task<FanCupAccountResult> RegisterAsync(
        FanCupRegisterRequest request,
        CancellationToken cancellationToken = default);

    Task<FanCupAccountResult> LoginAsync(
        FanCupLoginRequest request,
        CancellationToken cancellationToken = default);

    Task LogoutAsync(CancellationToken cancellationToken = default);
}

public interface ICurrentFanCupUserContext
{
    Guid? UserId { get; }

    void SignIn(Guid userId);

    void SignOut();
}

public sealed record FanCupRegisterRequest(
    string DisplayName,
    string Email,
    string Password,
    string PasswordConfirmation,
    string CountryCode,
    bool AcceptedTerms);

public sealed record FanCupLoginRequest(
    string Email,
    string Password);

public sealed record FanCupAccountResult(
    bool Succeeded,
    string Message,
    FanCupAccountSession? Session = null);

public sealed record FanCupAccountSession(
    Guid UserId,
    string DisplayName,
    string Email,
    string CountryCode);
