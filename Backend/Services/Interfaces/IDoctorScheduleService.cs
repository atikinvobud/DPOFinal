using Backend.DTOs;
using Backend.Share;

namespace Backend.Services;

public interface IDoctorScheduleService
{
    Task<Result<bool>> Create(
        CreateDoctorScheduleDTO dto);

    Task<Result<bool>> Update(PutDoctorScheduleDTO putDoctorScheduleDTO);

    Task<Result<bool>> Delete(
        Guid scheduleId,
        DeleteDoctorScheduleDTO deleteDoctorScheduleDTO);

    Task<Result<List<CreateDoctorScheduleDTO>>>
        GetSchedules(
            Guid userId);
    Task<Result<List<CreateDoctorScheduleDTO>>> GetAll();
}