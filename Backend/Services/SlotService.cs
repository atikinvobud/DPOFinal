using Backend.DTOs;
using Backend.Models.Entities;
using Backend.Repositories;
using Backend.Share;

namespace Backend.Services;

public class SlotService : ISlotService
{
    private readonly ISlotRepository _repository;
    private readonly IUSerRepository _userRepository;

    public SlotService(
        ISlotRepository repository, IUSerRepository userRepository)
    {
        _repository = repository;
        _userRepository = userRepository;
    }

    public async Task<Result<bool>> GenerateSlots(
        GenerateSlotsDTO dto)
    {
        Doctor? doctor =
            await _repository
                .GetDoctorWithSchedule(
                    dto.DoctorId);

        if (doctor == null)
        {
            return Result<bool>.Error(
                ErrorCode.DoctorNotFound);
        }

        if (doctor.specializationEntity == null)
        {
            return Result<bool>.Error(
                ErrorCode.SpecNotFound);
        }

        int duration =
            doctor.specializationEntity
                .SlotTime;

        Guid freeStatusId =
            Guid.Parse(
                "a31c9883-d1f2-44a5-b034-bd2979b1440c");

        List<Slot> slots = [];

        for (
            DateOnly date = dto.StartDate;
            date <= dto.EndDate;
            date = date.AddDays(1))
        {
            int dayOfWeek =
                (int)date
                    .ToDateTime(TimeOnly.MinValue)
                    .DayOfWeek;

            DoctorSchedule? schedule =
                doctor.doctorSchedulesEntities
                    .FirstOrDefault(
                        s => s.DayOfWeek == dayOfWeek);

            if (schedule == null)
            {
                continue;
            }

            TimeOnly currentTime =
                schedule.StartTime;

            while (
                currentTime.AddMinutes(duration)
                <= schedule.EndTime)
            {
                DateTime slotStart =
                    date.ToDateTime(
                        currentTime);

                bool exists =
                    await _repository
                        .SlotExists(
                            doctor.Id,
                            slotStart);

                if (!exists)
                {
                    slots.Add(
                        new Slot
                        {
                            Id = Guid.NewGuid(),

                            DoctorId =
                                doctor.Id,

                            PatientId =
                                null,

                            TimeOfStart =
                                slotStart,

                            StatusId =
                                freeStatusId,

                            OverAll =
                                string.Empty
                        });
                }

                currentTime =
                    currentTime.AddMinutes(
                        duration);
            }
        }

        if (slots.Count > 0)
        {
            await _repository
                .CreateSlots(slots);
        }

        return Result<bool>.Success(
            true);
    }

    public async Task<Result<bool>> BookSlot(BookSlotDTO dto, Guid userId)
    {
        Slot? slot =
            await _repository.GetSlot(dto.SlotId);

        if (slot == null)
        {
            return Result<bool>.Error(
                ErrorCode.SlotNotFound);
        }

        if (slot.PatientId != null)
        {
            return Result<bool>.Error(
                ErrorCode.SlotBusy);
        }

        slot.PatientId = await _userRepository.GetPatientId(userId);

        slot.StatusId =Guid.Parse("1c03a5d7-48f8-4f2e-b896-9cb29f44454c");

        await _repository.Update();

        return Result<bool>.Success(true);
    }
    public async Task<Result<bool>>AddMedicine(AddMedicineDTO dto)
    {
        SlotMedicine prescription =
            new()
            {
                Id = Guid.NewGuid(),
                SlotId = dto.SlotId,
                MedicineId = dto.MedicineId,
            };

        await _repository
            .AddPrescription(
                prescription);

        return Result<bool>.Success(true);
    }
    public async Task<Result<bool>>ChangeStatus(
        ChangeSlotStatusDTO dto)
    {
        Slot? slot =
            await _repository
                .GetSlot(dto.SlotId);

        if (slot == null)
        {
            return Result<bool>.Error(
                ErrorCode.SlotNotFound);
        }

        slot.StatusId =
            dto.StatusId;

        await _repository.Update();

        return Result<bool>.Success(true);
    }

    public async Task<
    Result<List<SlotResponseDTO>>>
    GetSlots(
        SlotFilterDTO filter)
    {
        List<Slot> slots =
            await _repository
                .GetSlots(filter);

        return Result<
            List<SlotResponseDTO>>
            .Success(
                slots
                    .Select(
                        s => s.ToDTO())
                    .ToList());
    }

    public async Task<Result<List<SlotResponseDTO>>> GetMySlots(Guid userId)
    {
        var slots = await _repository.GetMySlots(userId);
        List<SlotResponseDTO> dtos = new List<SlotResponseDTO>();
        foreach (var slot in slots)
        {
            dtos.Add(slot.ToDTO());
        }
        return Result<List<SlotResponseDTO>>.Success(dtos);
    }

    public async Task<Result<bool>> DeleteSlot(DeleteSlotDTO deleteSlotDTO)
    {
        var result = await _repository.DeleteSlot(deleteSlotDTO.SlotId);
        if (result == false) return Result<bool>.Error(ErrorCode.SlotNotFound);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<GetExtendedSlot>>> GetDoctorSlots(Guid userId)
    {
        var slots = await _repository.GetDoctorSlots(userId);
        List<GetExtendedSlot> dtos = new List<GetExtendedSlot>();
        foreach (var slot in slots)
        {
            dtos.Add(slot.ToExtDTO());
        }
        return Result<List<GetExtendedSlot>>.Success(dtos);
    }

    public async Task<Result<bool>> UpdateOverAll(PutOverAllDTO putOverAllDTO)
    {
        Slot? slot = await _repository.GetSlot(putOverAllDTO.SlotId);
        if(slot is null) return Result<bool>.Error(ErrorCode.SlotNotFound);
        slot.OverAll = putOverAllDTO.OverAll;
        await _repository.Update();
        return Result<bool>.Success(true);
    }
}