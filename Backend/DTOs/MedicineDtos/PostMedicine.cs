namespace Back.Dtos;

public record PostMedicineDTO
{
    public string Name { get; set; } = null!;
    public double Dosage { get; set; } = 0;
    public string RulesOfTaking { get; set; } = null!;
}