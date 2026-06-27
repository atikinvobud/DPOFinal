namespace Backend.DTOs;

public record GenerateSlotsDTO
{
    public Guid DoctorId { get; init; }

    public DateOnly StartDate { get; init; }

    public DateOnly EndDate { get; init; }
}