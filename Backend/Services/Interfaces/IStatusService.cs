using Back.Dtos;
using Backend.Share;

namespace Back.Services;

public interface IStatusService
{
    Task<Result<Guid>> Create(PostStatusDTO postStatusDTO);
    Task<Result<bool>> Delete(DeleteStatusDTO deleteStatusDTO);
    Task<Result<List<GetStatusDTO>>> GetAll();
    Task<Result<bool>> Update(PutStatusDTO putStatusDTO);
}