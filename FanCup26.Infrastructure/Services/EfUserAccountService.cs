using FanCup26.Application.Contracts;
using FanCup26.Infrastructure.Persistence;
using FanCup26.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace FanCup26.Infrastructure.Services;

public sealed class EfUserAccountService : IUserAccountService
{
    private readonly FanCup26DbContext _dbContext;
    private readonly ICurrentFanCupUserContext _currentUser;

    public EfUserAccountService(
        FanCup26DbContext dbContext,
        ICurrentFanCupUserContext currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task<FanCupAccountResult> RegisterAsync(
        FanCupRegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = ValidateRegistration(request);
        if (validation is not null)
        {
            return validation;
        }

        var email = request.Email.Trim();
        var normalizedEmail = NormalizeEmail(email);
        var displayName = request.DisplayName.Trim();
        var countryCode = NormalizeCountryCode(request.CountryCode);

        var emailExists = await _dbContext.Users
            .AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            return new FanCupAccountResult(false, "Ja existe uma conta com este email.");
        }

        await EnsureCountryExistsAsync(countryCode, cancellationToken);

        var user = new FanCupUserEntity
        {
            Id = Guid.NewGuid(),
            DisplayName = displayName,
            Email = email,
            NormalizedEmail = normalizedEmail,
            PasswordHash = PasswordHashing.Hash(request.Password),
            CountryCode = countryCode,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _currentUser.SignIn(user.Id);

        return new FanCupAccountResult(
            true,
            "Conta criada.",
            ToSession(user));
    }

    public async Task<FanCupAccountResult> LoginAsync(
        FanCupLoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return new FanCupAccountResult(false, "Preenche email e palavra-passe.");
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(item => item.NormalizedEmail == normalizedEmail, cancellationToken);

        if (user is null ||
            string.IsNullOrWhiteSpace(user.PasswordHash) ||
            !PasswordHashing.Verify(request.Password, user.PasswordHash))
        {
            return new FanCupAccountResult(false, "Email ou palavra-passe invalidos.");
        }

        _currentUser.SignIn(user.Id);

        return new FanCupAccountResult(
            true,
            "Sessao iniciada.",
            ToSession(user));
    }

    public Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        _currentUser.SignOut();
        return Task.CompletedTask;
    }

    private async Task EnsureCountryExistsAsync(string countryCode, CancellationToken cancellationToken)
    {
        if (await _dbContext.Countries.AnyAsync(country => country.Code == countryCode, cancellationToken))
        {
            return;
        }

        _dbContext.Countries.Add(new CountryEntity
        {
            Code = countryCode,
            Name = countryCode,
            PlayerCount = 0,
            Points = 0,
            Accuracy = 0m
        });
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

    private static FanCupAccountSession ToSession(FanCupUserEntity user)
    {
        return new FanCupAccountSession(
            user.Id,
            user.DisplayName,
            user.Email ?? string.Empty,
            user.CountryCode);
    }

    private static string NormalizeEmail(string email) =>
        email.Trim().ToUpperInvariant();

    private static string NormalizeCountryCode(string countryCode) =>
        string.IsNullOrWhiteSpace(countryCode) ? "PT" : countryCode.Trim().ToUpperInvariant();
}
