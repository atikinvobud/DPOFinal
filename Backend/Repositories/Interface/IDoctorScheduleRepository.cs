using Backend.Models.Entities;

namespace Backend.Repositories;

public interface IDoctorScheduleRepository
{
    Task<bool> ExistsByDoctorAndDay(
        Guid doctorId,
        int dayOfWeek);

    Task Create(
        DoctorSchedule schedule);

    Task<bool> Delete(
        Guid scheduleId);

    Task<List<DoctorSchedule>>
        GetDoctorSchedules(
            Guid doctorId);
    Task<DoctorSchedule?> GetSchedule(Guid scheduleId);
    Task Update();
    Task<List<DoctorSchedule>> GetAllSchedules();
}