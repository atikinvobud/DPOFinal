namespace Backend.Models.Entities;

public class Doctor
{
    public Guid Id { get; set; }
    public required Guid UserId { get; set; }
    public required Guid SpecializationId { get; set; }

    public User? userEntity { get; set; }
    public Specialization? specializationEntity { get; set; }
    public List<Slot> slotsEntity { get; set; } = new List<Slot>();
    public List<DoctorSchedule> doctorSchedulesEntities { get; set;} =new List<DoctorSchedule>();
}