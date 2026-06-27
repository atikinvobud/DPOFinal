using Back.Dtos;
using Backend.Share;

namespace Back.Services;

public interface IMedicineService
{
    Task<Result<Guid>> Create(PostMedicineDTO postMedicineDTO);
    Task<Result<bool>> Delete(DeleteMedicineDTO deleteMedicineDTO);
    Task<Result<List<GetMedidicneDTO>>> GetAll();
    Task<Result<bool>> Update(PutMedicineDTO putMedicineDTO);
}