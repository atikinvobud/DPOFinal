namespace Backend.DTOs;
public class SlotFilterDTO
{
    public Guid? DoctorId { get; set; }

    public Guid? SpecializationId { get; set; }

    public Guid? StatusId { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}