namespace Backend.Models.Entities;

public class DoctorSchedule
{
    public Guid Id { get; set; }
    public required Guid DoctorId { get; set; }
    public required int DayOfWeek { get; set; }
    public required TimeOnly StartTime { get; set; }
    public required TimeOnly EndTime { get; set; }
    public required string Address { get; set; }

    public Doctor? doctorEntity { get; set; }
}