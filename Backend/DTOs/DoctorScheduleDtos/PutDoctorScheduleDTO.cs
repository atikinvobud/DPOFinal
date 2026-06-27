namespace Backend.DTOs;

public class PutDoctorScheduleDTO
{
    public Guid Id { get; set; }
    public Guid? DoctorId { get; set; }
    public int? DayOfWeek { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }
    public string? Address { get; set; }
}