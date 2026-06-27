using System.Security.Cryptography;
using System.Text;
using Backend.Models.Entities;
using Backend.Repositories;

namespace Backend.Services;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly IRefreshTokenRepository _repository;

    public RefreshTokenService(IRefreshTokenRepository repository)
    {
        _repository = repository;
    }

    public async Task<string> CreateToken(User user)
    {
        var existing = await _repository.GetToken(user.Id);
        if (existing != null)
            await _repository.DeleteToken(existing);

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(64));

        var refreshToken = new RefreshToken()
        {
            Id = user.Id,
            HashToken = Hash(token),
            ExpiresAt = DateTime.UtcNow.AddDays(10)
        };

        await _repository.CreateToken(refreshToken);

        return token;
    }

    public async Task<bool> IsTokenValid(string token, Guid id)
    {
        var stored = await _repository.GetToken(id);

        if (stored is null)
            return false;

        if (stored.ExpiresAt < DateTime.UtcNow)
            return false;

        var isValid = stored.HashToken == Hash(token);



        return isValid;
    }

    public async Task<bool> DeleteToken(string token, Guid id)
    {
        var stored = await _repository.GetToken(id);

        if (stored is null)
            return false;

        if (stored.ExpiresAt < DateTime.UtcNow)
            return false;

        if (stored.HashToken != Hash(token))
            return false;

        await _repository.DeleteToken(stored);
        return true;
    }

    private static string Hash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(input);
        return Convert.ToBase64String(sha.ComputeHash(bytes));
    }
}