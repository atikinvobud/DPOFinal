namespace Back.Dtos;

public record PutStatusDTO
{
    public Guid Id { get; set; }
    public string? Name { get; set; } 

}