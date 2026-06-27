using Backend.DTOs;
using Backend.Models.Entities;

namespace Backend.Repositories;
public interface ISlotRepository
{
    Task<Doctor?> GetDoctorWithSchedule(
        Guid doctorId);

    Task<bool> SlotExists(
        Guid doctorId,
        DateTime startTime);

    Task CreateSlots(
        List<Slot> slots);
    Task<Slot?> GetSlot(Guid slotId);
    Task Update();
    Task AddPrescription(SlotMedicine prescription);
    Task<List<Slot>> GetSlots(SlotFilterDTO filter);
    Task<List<Slot>> GetMySlots(Guid userId);
    Task<List<Slot>> GetDoctorSlots(Guid userId);
    Task<bool> DeleteSlot(Guid slotId);
}