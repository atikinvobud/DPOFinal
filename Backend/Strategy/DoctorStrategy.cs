using Backend.DTOs;
using Backend.Models.Entities;
using Backend.Repositories;

namespace Backend.Strategies;

public class DoctorRegistrationStrategy
    : IRegistrationStrategy
{
    private readonly IUSerRepository _repository;

    public DoctorRegistrationStrategy(
        IUSerRepository repository)
    {
        _repository = repository;
    }

    public string Role => "Doctor";

    public async Task CreateRoleEntityAsync(
        User user,
        RegistrDTO dto)
    {
        Doctor doctor = new()
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            SpecializationId = dto.SpecializationId!.Value,
        };

        await _repository.CreateDoctor(doctor);
    }
}