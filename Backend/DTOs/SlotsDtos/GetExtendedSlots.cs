namespace Backend.DTOs;

public record GetExtendedSlot
{
    public Guid Id { get; set; }
    public DateTime TimeOfStart { get; set; }
    public Guid DoctorId { get; set; }
    public string DoctorName { get; set; } = null!;
    public Guid PatientId { get; set; }
    public required string PatientName { get; set;}
    public required string PhoneNumber { get; set; }
    public required Guid SpecializationId { get; set; }
    public string Specialization { get; set; } = null!;
    public required Guid StatusdId { get; set; }
    public string Status { get; set; } = null!;
    public string OverAll { get; set; } = null!;
}
