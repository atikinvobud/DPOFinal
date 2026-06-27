using System.Reflection.Metadata.Ecma335;
using Back.Dtos;
using Back.Extensions;
using Backend.Models;
using Backend.Models.Entities;
using Backend.Share;
using Microsoft.EntityFrameworkCore;

namespace Back.Services;

public class MedicineService : IMedicineService
{
    private readonly Context context;

    public MedicineService(Context context)
    {
        this.context = context;
    }
    public async Task<Result<List<GetMedidicneDTO>>> GetAll()
    {
        List<Medicine> entities = await context.Medicines.ToListAsync();
        List<GetMedidicneDTO> result = new List<GetMedidicneDTO>();
        foreach (var entity in entities)
        {
            result.Add(entity.ToDTO());
        }
        return Result<List<GetMedidicneDTO>>.Success(result);
    }
    public async Task<Result<bool>> Delete(DeleteMedicineDTO deleteMedicineDTO)
    {
        Medicine? entity = await context.Medicines.FindAsync(deleteMedicineDTO.Id);
        if (entity is null) return Result<bool>.Error(ErrorCode.MedicineNotFound);
        context.Medicines.Remove(entity!);
        await context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }

    public async Task<Result<Guid>> Create(PostMedicineDTO postMedicineDTO)
    {
        Medicine entity = postMedicineDTO.ToEntity();
        await context.Medicines.AddAsync(entity);
        await context.SaveChangesAsync();
        return Result<Guid>.Success(entity.Id);
    }
    public async Task<Result<bool>> Update(PutMedicineDTO putMedicineDTO)
    {
        Medicine? entity = await context.Medicines.FindAsync(putMedicineDTO.Id);
        if (entity is null) return Result<bool>.Error(ErrorCode.MedicineNotFound);
        entity!.Update(putMedicineDTO);
        await context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }
}