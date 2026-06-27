using Backend.DTOs;
using Backend.Models.Entities;
using Backend.Repositories;
using Backend.Share;

namespace Backend.Services;

public class DoctorScheduleService
    : IDoctorScheduleService
{
    private readonly IUSerRepository _doctorRepository;

    private readonly IDoctorScheduleRepository _scheduleRepository;

    public DoctorScheduleService(
        IUSerRepository doctorRepository,
        IDoctorScheduleRepository scheduleRepository)
    {
        _doctorRepository =
            doctorRepository;

        _scheduleRepository =
            scheduleRepository;
    }

    public async Task<Result<bool>> Create(
        CreateDoctorScheduleDTO dto)
    {
        var doctor =
            await _doctorRepository
                .ExistDoctor(dto.DoctorId);

        if (doctor is null)
        {
            return Result<bool>.Error(
                ErrorCode.AccessDenied);
        }

        bool exists =
            await _scheduleRepository
                .ExistsByDoctorAndDay(
                    doctor.Id,
                    dto.DayOfWeek);

        if (exists)
        {
            return Result<bool>.Error(
                ErrorCode.ScheduleAlreadyExists);
        }

        var schedule =
            new DoctorSchedule
            {
                Id = Guid.NewGuid(),
                DoctorId = doctor.Id,
                DayOfWeek = dto.DayOfWeek,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Address = dto.Address
            };

        await _scheduleRepository
            .Create(schedule);

        return Result<bool>
            .Success(true);
    }

    public async Task<Result<bool>> Delete(
        Guid scheduleId,
        DeleteDoctorScheduleDTO deleteDoctorScheduleDTO)
    {
        var doctor =
            await _doctorRepository
                .ExistDoctor(deleteDoctorScheduleDTO.DoctorId);

        if (doctor is null)
        {
            return Result<bool>.Error(
                ErrorCode.AccessDenied);
        }

        bool result =
            await _scheduleRepository
                .Delete(scheduleId);

        return Result<bool>
            .Success(result);
    }

    public async  Task<Result<List<CreateDoctorScheduleDTO>>> GetAll()
    {
        List<DoctorSchedule> schedules = await _scheduleRepository.GetAllSchedules();
        List<CreateDoctorScheduleDTO> result = new List<CreateDoctorScheduleDTO>();
        foreach (DoctorSchedule schedule in schedules)
        {
            var dto = new CreateDoctorScheduleDTO
            {
                DoctorId = schedule.Id,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
                Address = schedule.Address,
            };
            result.Add(dto);
        }
        return Result<List<CreateDoctorScheduleDTO>>.Success(result);
    }

    public async Task<
        Result<List<CreateDoctorScheduleDTO>>>
        GetSchedules(Guid userId)
    {
        var doctor =
            await _doctorRepository
                .ExistDoctorUserId(userId);

        if (doctor is null)
        {
            return Result<List<CreateDoctorScheduleDTO>>
                .Error(ErrorCode.AccessDenied);
        }

        var schedules =
            await _scheduleRepository
                .GetDoctorSchedules(
                    doctor.Id);

        var dto =
            schedules
                .Select(x =>
                    new CreateDoctorScheduleDTO
                    {
                        DoctorId =x.Id,
                        DayOfWeek =
                            x.DayOfWeek,

                        StartTime =
                            x.StartTime,

                        EndTime =
                            x.EndTime,
                        Address = x.Address,
                    })
                .ToList();

        return Result<
            List<CreateDoctorScheduleDTO>>
            .Success(dto);
    }

    public async Task<Result<bool>> Update(PutDoctorScheduleDTO putDoctorScheduleDTO)
    {
        DoctorSchedule? schedule = await _scheduleRepository.GetSchedule(putDoctorScheduleDTO.Id);
        if(schedule is null) return Result<bool>.Error(ErrorCode.ScheduleNotFound);
        schedule.DoctorId = putDoctorScheduleDTO.DoctorId ?? schedule.DoctorId;
        schedule.DayOfWeek = putDoctorScheduleDTO.DayOfWeek ?? schedule.DayOfWeek;
        schedule.StartTime = putDoctorScheduleDTO.StartTime ?? schedule.StartTime;
        schedule.EndTime = putDoctorScheduleDTO.EndTime ?? schedule.EndTime;
        schedule.Address = putDoctorScheduleDTO.Address ?? schedule.Address;
        await _scheduleRepository.Update();
        return Result<bool>.Success(true);
    }
}