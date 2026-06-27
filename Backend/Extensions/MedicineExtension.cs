using Back.Dtos;
using Backend.Models.Entities;


namespace Back.Extensions;

public static class MedicineExtensions
{
    public static GetMedidicneDTO ToDTO(this Medicine medicineEntity)
    {
        return new()
        {
            Id = medicineEntity.Id,
            Name = medicineEntity.Name,
            Dosage = medicineEntity.Dosage,
            RulesOfTaking = medicineEntity.RulesOfTaking
        };
    }

    public static Medicine ToEntity(this PostMedicineDTO postMedicineDTO)
    {
        return new ()
        {
            Id =Guid.NewGuid(),
            Name = postMedicineDTO.Name,
            Dosage = postMedicineDTO.Dosage,
            RulesOfTaking = postMedicineDTO.RulesOfTaking
        };
    }

    public static void Update(this Medicine medicineEntity, PutMedicineDTO putMedicineDTO)
    {
        medicineEntity.Name = putMedicineDTO.Name ?? medicineEntity.Name;
        medicineEntity.Dosage = putMedicineDTO.Dosage ?? medicineEntity.Dosage;
        medicineEntity.RulesOfTaking = putMedicineDTO.RulesOfTaking ?? medicineEntity.RulesOfTaking;
    } 
}