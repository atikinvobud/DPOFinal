namespace Backend.Models.Entities;

public class Patient
{
    public Guid Id { get; set; }
    public required Guid UserId { get; set; }
    public required string Phone { get; set; }
    
    public User? userEntity { get; set; }
    public List<Slot> slotsEntities { get; set; } = new List<Slot>();
}