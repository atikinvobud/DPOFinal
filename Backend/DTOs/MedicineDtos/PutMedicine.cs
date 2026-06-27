namespace Back.Dtos;

public record PutMedicineDTO
{
    public Guid Id { get; set; }
    public string? Name { get; set; } 
    public double? Dosage { get; set; }
    public string? RulesOfTaking { get; set; }

}