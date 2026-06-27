namespace Backend.DTOs;

public record ChangeSlotStatusDTO
{
    public Guid SlotId { get; set; }

    public Guid StatusId { get; set; }
}