namespace Back.Dtos;

public record PutSpecializationDTO
{
    public Guid Id { get; set; }
    public string? Name { get; set; } 
    public  int? SlotTime { get; set; }
}