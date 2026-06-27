namespace Backend.Models.Entities;

public class Notification
{
    public Guid Id { get; set; }
    public required Guid SlotId { get; set; }
    public required DateTime TimeOfSend { get; set; }
    public required string Message { get; set; }
    
    public Slot? slotEntity { get; set; }
}