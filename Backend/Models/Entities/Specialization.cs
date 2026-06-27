namespace Backend.Models.Entities;

public class Specialization
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required int SlotTime { get; set; }
    
    public List<Doctor> doctorEntities { get; set; } = new List<Doctor>();
}