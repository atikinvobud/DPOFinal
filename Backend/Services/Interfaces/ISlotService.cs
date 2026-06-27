using Backend.DTOs;
using Backend.Share;
namespace Backend.Services;
public interface ISlotService
{
    Task<Result<bool>> UpdateOverAll(PutOverAllDTO putOverAllDTO);
    Task<Result<bool>> GenerateSlots(
        GenerateSlotsDTO dto);
    Task<Result<bool>> BookSlot(BookSlotDTO dto, Guid userId);
    Task<Result<bool>>AddMedicine(AddMedicineDTO dto);
    Task<Result<bool>>ChangeStatus(ChangeSlotStatusDTO dto);
    Task<Result<List<SlotResponseDTO>>> GetSlots(SlotFilterDTO filter);
    Task<Result<List<SlotResponseDTO>>> GetMySlots(Guid userId);
    Task<Result<List<GetExtendedSlot>>> GetDoctorSlots(Guid userId);
    Task<Result<bool>> DeleteSlot(DeleteSlotDTO deleteSlotDTO);
}