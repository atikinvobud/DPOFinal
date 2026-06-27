namespace Back.Dtos;

public record GetSpecializationDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public  int SlotTime { get; set; }
}