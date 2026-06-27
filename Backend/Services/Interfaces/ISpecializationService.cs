using Back.Dtos;
using Backend.Share;

namespace Back.Services;

public interface ISpecializationService
{
    Task<Result<Guid>> Create(PostSpecaializationDTO postSpecaializationDTO);
    Task<Result<bool>> Delete(DeleteSpecializationDTO deleteSpecializationDTO);
    Task<Result<List<GetSpecializationDTO>>> GetAll();
    Task<Result<bool>> Update(PutSpecializationDTO putSpecializationDTO);
}