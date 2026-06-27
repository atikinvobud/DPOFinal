namespace Back.Dtos;

public record GetMedidicneDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public double Dosage { get; set; } = 0;
    public string RulesOfTaking { get; set; } = null!;
}