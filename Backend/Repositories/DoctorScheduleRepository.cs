using Backend.Models;
using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories;

public class DoctorScheduleRepository
    : IDoctorScheduleRepository
{
    private readonly Context _context;

    public DoctorScheduleRepository(
        Context context)
    {
        _context = context;
    }

    public Task<bool> ExistsByDoctorAndDay(
        Guid doctorId,
        int dayOfWeek)
    {
        return _context.DoctorSchedules
            .AnyAsync(x =>
                x.DoctorId == doctorId &&
                x.DayOfWeek == dayOfWeek);
    }

    public async Task Create(
        DoctorSchedule schedule)
    {
        _context.DoctorSchedules
            .Add(schedule);

        await _context.SaveChangesAsync();
    }

    public async Task<bool> Delete(
        Guid scheduleId)
    {
        var schedule =
            await _context.DoctorSchedules
                .FirstOrDefaultAsync(
                    x => x.Id == scheduleId);

        if (schedule is null)
            return false;

        _context.DoctorSchedules
            .Remove(schedule);

        await _context.SaveChangesAsync();

        return true;
    }

    public Task<List<DoctorSchedule>>
        GetDoctorSchedules(
            Guid doctorId)
    {
        return _context.DoctorSchedules
            .Where(x =>
                x.DoctorId == doctorId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<DoctorSchedule?> GetSchedule(Guid scheduleId)
    {
        return await _context.DoctorSchedules.FirstOrDefaultAsync(s => s.Id == scheduleId);
    }

    public async Task Update()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<List<DoctorSchedule>> GetAllSchedules()
    {
        return await _context.DoctorSchedules.ToListAsync();
    }
}