namespace Backend.Models.Entities;

public class Admin
{
    public Guid Id { get; set;}
    public required Guid UserId { get; set;}
    
    public User? userEntity { get; set;}
    
}