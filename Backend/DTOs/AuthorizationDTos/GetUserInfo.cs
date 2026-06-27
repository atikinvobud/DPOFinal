namespace Backend.DTOs;

public record GetuserInfo
{
    public required Guid userId { get; set; }
    public required string Email { get; set; }
    public required string Fullname { get; set; }
    public required string PhoneNumber { get; set; }
}