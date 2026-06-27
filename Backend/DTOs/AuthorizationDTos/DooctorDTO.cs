namespace Backend.DTOs;

public record GetDoctorDTO
{
    public required Guid Id { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    
}