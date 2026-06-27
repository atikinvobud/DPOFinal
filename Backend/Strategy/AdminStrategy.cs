using Backend.DTOs;
using Backend.Models.Entities;
using Backend.Repositories;

namespace Backend.Strategies;

public class AdminRegistrationStrategy
    : IRegistrationStrategy
{
    private readonly IUSerRepository _repository;

    public AdminRegistrationStrategy(
        IUSerRepository repository)
    {
        _repository = repository;
    }

    public string Role => "Admin";

    public async Task CreateRoleEntityAsync(
        User user,
        RegistrDTO dto)
    {
        Admin admin = new()
        {
            Id = Guid.NewGuid(),
            UserId = user.Id
        };

        await _repository.CreateAdmin(admin);
    }
}