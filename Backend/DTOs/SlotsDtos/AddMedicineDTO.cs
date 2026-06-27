namespace Backend.DTOs;
public record AddMedicineDTO
{
    public Guid SlotId { get; set; }

    public Guid MedicineId { get; set; }

}