namespace Backend.Models.Entities;

public class User
{
    public Guid Id { get; set; }
    public required string Email { get; set;}
    public required string HashPassword { get; set;}
    public required string FullName { get; set;}
    
    public RefreshToken? refreshTokenEntity { get; set; }
    public Doctor? Doctor { get; set; }
    public Patient? Patient { get; set; }
    public Admin? Admin { get; set; }
}