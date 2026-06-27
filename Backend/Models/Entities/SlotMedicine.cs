namespace Backend.Models.Entities;

public class SlotMedicine
{
    public Guid Id { get; set; }
    public required Guid SlotId { get; set;}
    public required Guid MedicineId { get; set; }

    public Slot? slotEntity { get; set; }
    public Medicine? medicineEntity { get; set; }
}