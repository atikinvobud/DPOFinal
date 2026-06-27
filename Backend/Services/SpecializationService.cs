using System.Reflection.Metadata.Ecma335;
using Back.Dtos;
using Back.Extensions;
using Backend.Models;
using Backend.Models.Entities;
using Backend.Share;
using Microsoft.EntityFrameworkCore;

namespace Back.Services;

public class SpecializationService : ISpecializationService
{
    private readonly Context context;

    public SpecializationService(Context context)
    {
        this.context = context;
    }
    public async Task<Result<List<GetSpecializationDTO>>> GetAll()
    {
        List<Specialization> entities = await context.SlotsSpecialization.ToListAsync();
        List<GetSpecializationDTO> result = new List<GetSpecializationDTO>();
        foreach (var entity in entities)
        {
            result.Add(entity.ToDTO());
        }
        return Result<List<GetSpecializationDTO>>.Success(result);
    }
    public async Task<Result<Guid>>Create(PostSpecaializationDTO postSpecaializationDTO)
    {
        Specialization entity = postSpecaializationDTO.ToEntity();
        await context.SlotsSpecialization.AddAsync(entity);
        await context.SaveChangesAsync();
        return Result<Guid>.Success(entity.Id);
    }
    public async Task<Result<bool>> Update(PutSpecializationDTO putSpecializationDTO)
    {
        Specialization? entity = await context.SlotsSpecialization.FindAsync(putSpecializationDTO.Id);
        if (entity is null) return Result<bool>.Error(ErrorCode.SpecNotFound);
        entity!.Update(putSpecializationDTO);
        await context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }
    public async Task<Result<bool>> Delete(DeleteSpecializationDTO deleteSpecializationDTO)
    {
        Specialization? entity = await context.SlotsSpecialization.FindAsync(deleteSpecializationDTO.Id);
        if (entity is null) return Result<bool>.Error(ErrorCode.SpecNotFound);
        context.SlotsSpecialization.Remove(entity!);
        await context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }
}