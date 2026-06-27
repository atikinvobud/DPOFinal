using Backend.DTOs;
using Backend.Models.Entities;
using Backend.Repositories;

namespace Backend.Strategies;

public class PatientRegistrationStrategy
    : IRegistrationStrategy
{
    private readonly IUSerRepository _repository;

    public PatientRegistrationStrategy(
        IUSerRepository repository)
    {
        _repository = repository;
    }

    public string Role => "Patient";

    public async Task CreateRoleEntityAsync(
        User user,
        RegistrDTO dto)
    {
        Patient patient = new()
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Phone = dto.PhoneNumber!
        };

        await _repository.CreatePatient(patient);
    }
}