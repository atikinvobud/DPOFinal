using Backend.DTOs;
using Backend.Models.Entities;

namespace Backend.Strategies;

public interface IRegistrationStrategy
{
    string Role { get; }

    Task CreateRoleEntityAsync(
        User user,
        RegistrDTO dto);
}