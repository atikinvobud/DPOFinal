namespace Backend.Models.Entities;

public class Status
{
    public Guid Id { get; set; }
    public required string Name { get; set; }

    public List<Slot> slotEntities { get; set; } = new List<Slot>();
}