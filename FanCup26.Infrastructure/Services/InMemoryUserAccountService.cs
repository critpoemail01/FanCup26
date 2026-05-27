using System.Collections.Concurrent;
using FanCup26.Application.Contracts;

namespace FanCup26.Infrastructure.Services;

public sealed class InMemoryUserAccountService : IUserAccountService
{
    private static readonly ConcurrentDictionary<string, InMemoryUser> Users = new(StringComparer.OrdinalIgnoreCase);

    private readonly ICurrentFanCupUserContext _currentUser;

    public InMemoryUserAccountService(ICurrentFanCupUserContext currentUser)
    {
        _currentUser = currentUser;
    }

    public Task<FanCupAccountResult> RegisterAsync(
        FanCupRegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = ValidateRegistration(request);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        var email = request.Email.Trim();
        var normalizedEmail = NormalizeEmail(email);
        var user = new InMemoryUser(
            Guid.NewGuid(),
            request.DisplayName.Trim(),
            email,
            request.CountryCode.Trim().ToUpperInvariant(),
            PasswordHashing.Hash(request.Password));

        if (!Users.TryAdd(normalizedEmail, user))
        {
            return Task.FromResult(new FanCupAccountResult(false, "Ja existe uma conta com este email."));
        }

        _currentUser.SignIn(user.Id);

        return Task.FromResult(new FanCupAccountResult(
            true,
            "Conta criada.",
            ToSession(user)));
    }

    public Task<FanCupAccountResult> LoginAsync(
        FanCupLoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return Task.FromResult(new FanCupAccountResult(false, "Preenche email e palavra-passe."));
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        if (!Users.TryGetValue(normalizedEmail, out var user) ||
            !PasswordHashing.Verify(request.Password, user.PasswordHash))
        {
            return Task.FromResult(new FanCupAccountResult(false, "Email ou palavra-passe invalidos."));
        }

        _currentUser.SignIn(user.Id);

        return Task.FromResult(new FanCupAccountResult(
            true,
            "Sessao iniciada.",
            ToSession(user)));
    }

    public Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        _currentUser.SignOut();
        return Task.CompletedTask;
    }

    private static FanCupAccountResult? ValidateRegistration(FanCupRegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName))
        {
            return new FanCupAccountResult(false, "Indica um nome de utilizador.");
        }

        if (request.DisplayName.Trim().Length is < 3 or > 80)
        {
            return new FanCupAccountResult(false, "O nome de utilizador deve ter entre 3 e 80 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(request.Email) ||
            !request.Email.Contains('@', StringComparison.Ordinal) ||
            request.Email.Trim().Length > 256)
        {
            return new FanCupAccountResult(false, "Indica um email valido.");
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
        {
            return new FanCupAccountResult(false, "A palavra-passe deve ter pelo menos 8 caracteres.");
        }

        if (!string.Equals(request.Password, request.PasswordConfirmation, StringComparison.Ordinal))
        {
            return new FanCupAccountResult(false, "As palavras-passe nao coincidem.");
        }

        if (!request.AcceptedTerms)
        {
            return new FanCupAccountResult(false, "Tens de aceitar os termos para criar conta.");
        }

        return null;
    }

    private static FanCupAccountSession ToSession(InMemoryUser user)
    {
        return new FanCupAccountSession(
            user.Id,
            user.DisplayName,
            user.Email,
            user.CountryCode);
    }

    private static string NormalizeEmail(string email) =>
        email.Trim().ToUpperInvariant();

    private sealed record InMemoryUser(
        Guid Id,
        string DisplayName,
        string Email,
        string CountryCode,
        string PasswordHash);
}
