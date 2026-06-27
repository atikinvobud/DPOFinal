namespace Backend.DTOs;

public class SlotResponseDTO
{
    public Guid Id { get; set; }

    public DateTime TimeOfStart { get; set; }

    public Guid DoctorId { get; set; }

    public string DoctorName { get; set; } = null!;

    public string Specialization { get; set; } = null!;

    public string Status { get; set; } = null!;
}