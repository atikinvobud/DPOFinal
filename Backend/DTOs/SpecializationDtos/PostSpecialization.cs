namespace Back.Dtos;

public record PostSpecaializationDTO
{
    public string Name { get; set; } = null!;
    public  int SlotTime { get; set; }
}