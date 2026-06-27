namespace Backend.DTOs;

public record PutOverAllDTO
{
    public required Guid SlotId { get; set; }
    public required string OverAll { get; set; }
}