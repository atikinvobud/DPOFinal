using System.Reflection.Metadata.Ecma335;
using Back.Dtos;
using Back.Extensions;
using Backend.Models;
using Backend.Models.Entities;
using Backend.Share;
using Microsoft.EntityFrameworkCore;

namespace Back.Services;

public class StatusService : IStatusService
{
    private readonly Context context;

    public StatusService(Context context)
    {
        this.context = context;
    }
    public async Task<Result<List<GetStatusDTO>>> GetAll()
    {
        List<Status> entities = await context.Status.ToListAsync();
        List<GetStatusDTO> result = new List<GetStatusDTO>();
        foreach (var entity in entities)
        {
            result.Add(entity.ToDTO());
        }
        return Result<List<GetStatusDTO>>.Success(result);
    }

    public async Task<Result<Guid>> Create(PostStatusDTO postStatusDTO)
    {
        Status entity = postStatusDTO.ToEntity();
        await context.Status.AddAsync(entity);
        await context.SaveChangesAsync();
        return Result<Guid>.Success(entity.Id);
    }

    public async Task<Result<bool>> Delete(DeleteStatusDTO deleteStatusDTO)
    {
        Status? entity = await context.Status.FindAsync(deleteStatusDTO.Id);
        if (entity is null) return Result<bool>.Error(ErrorCode.StatusNotFound);
        context.Status.Remove(entity!);
        await context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Update(PutStatusDTO putStatusDTO)
    {
        Status? entity = await context.Status.FindAsync(putStatusDTO.Id);
        if (entity is null) return Result<bool>.Error(ErrorCode.StatusNotFound);
        entity!.Update(putStatusDTO);
        await context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }
}