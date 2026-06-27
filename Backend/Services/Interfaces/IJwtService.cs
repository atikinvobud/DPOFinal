using Backend.Models.Entities;

namespace Backend.Services;

public interface IJwtService
{
    string GenerateToken(User user, string role);
    string GetCookieName();
    int GetExpireMinutes();
}