using Back.Dtos;
using Backend.Models.Entities;


namespace Back.Extensions;

public static class StatusExtensions
{
    public static GetStatusDTO ToDTO(this Status statusEntity)
    {
        return new()
        {
            Id = statusEntity.Id,
            Name = statusEntity.Name,
        };
    }

    public static Status ToEntity(this PostStatusDTO postStatusDTO)
    {
        return new ()
        {
            Id =Guid.NewGuid(),
            Name = postStatusDTO.Name
        };
    }

    public static void Update(this Status statusEntity, PutStatusDTO putStatusDTO)
    {
        statusEntity.Name = putStatusDTO.Name ?? statusEntity.Name;
    } 
}