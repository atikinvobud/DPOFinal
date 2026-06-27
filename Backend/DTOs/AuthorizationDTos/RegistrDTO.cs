namespace Backend.DTOs;

public record RegistrDTO
{
    public string Role { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string RepeatPassword { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? PhoneNumber { get; set;}
    public Guid? SpecializationId { get; set; }
}