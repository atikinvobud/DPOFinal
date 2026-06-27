using Back.Dtos;
using Backend.Models.Entities;


namespace Back.Extensions;

public static class SpecializationExtensions
{
    public static GetSpecializationDTO ToDTO(this Specialization specializationEntity)
    {
        return new()
        {
            Id = specializationEntity.Id,
            Name = specializationEntity.Name,
            SlotTime = specializationEntity.SlotTime
        };
    }

    public static Specialization ToEntity(this PostSpecaializationDTO postSpecaializationDTO)
    {
        return new ()
        {
            Id = Guid.NewGuid(),
            Name = postSpecaializationDTO.Name,
            SlotTime = postSpecaializationDTO.SlotTime,
        };
    }

    public static void Update(this Specialization specializationEntity, PutSpecializationDTO putSpecializationDTO)
    {
        specializationEntity.Name = putSpecializationDTO.Name ?? specializationEntity.Name;
        specializationEntity.SlotTime = putSpecializationDTO.SlotTime ?? specializationEntity.SlotTime;
    } 
}