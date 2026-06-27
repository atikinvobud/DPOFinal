using Backend.DTOs;
using Backend.Models;
using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories;
public class SlotRepository : ISlotRepository
{
    private readonly Context _context;

    public SlotRepository(Context context)
    {
        _context = context;
    }

    public async Task<Doctor?> GetDoctorWithSchedule(
        Guid doctorId)
    {
        return await _context.Doctors
            .Include(d => d.specializationEntity)
            .Include(d => d.doctorSchedulesEntities)
            .FirstOrDefaultAsync(
                d => d.Id == doctorId);
    }

    public async Task<bool> SlotExists(
        Guid doctorId,
        DateTime startTime)
    {
        return await _context.Slots
            .AnyAsync(
                s =>
                    s.DoctorId == doctorId &&
                    s.TimeOfStart == startTime);
    }

    public async Task CreateSlots(
        List<Slot> slots)
    {
        await _context.Slots.AddRangeAsync(slots);

        await _context.SaveChangesAsync();
    }
    public async Task<Slot?> GetSlot(Guid slotId)
    {
        return await _context.Slots
            .FirstOrDefaultAsync(s => s.Id == slotId);
    }

    public async Task Update()
    {
        await _context.SaveChangesAsync();
    }
    public async Task AddPrescription(
        SlotMedicine prescription)
    {
        await _context.SlotMedicines
            .AddAsync(prescription);

        await _context.SaveChangesAsync();
    }

    public async Task<List<Slot>> GetSlots(
    SlotFilterDTO filter)
    {
        IQueryable<Slot> query =
            _context.Slots
                .Include(s => s.doctorEntity)
                    .ThenInclude(d => d!.userEntity)
                .Include(s => s.doctorEntity)
                    .ThenInclude(d => d!.specializationEntity)
                .Include(s => s.statusEntity)
                .AsNoTracking();

        if (filter.DoctorId.HasValue)
        {
            query =
                query.Where(
                    s =>
                        s.DoctorId ==
                        filter.DoctorId.Value);
        }

        if (filter.SpecializationId.HasValue)
        {
            query =
                query.Where(
                    s =>
                        s.doctorEntity!
                            .SpecializationId ==
                        filter.SpecializationId.Value);
        }

        if (filter.StatusId.HasValue)
        {
            query =
                query.Where(
                    s =>
                        s.StatusId ==
                        filter.StatusId.Value);
        }

        query =
            query.OrderBy(
                s => s.TimeOfStart);

        return await query
            .Skip(
                (filter.Page - 1)
                * filter.PageSize)
            .Take(
                filter.PageSize)
            .ToListAsync();
    }

    public async Task<List<Slot>> GetMySlots(Guid userId)
    {
        var bookedSlots = _context.Slots.Include(s => s.doctorEntity)
            .ThenInclude(d => d!.userEntity).Include(s => s.doctorEntity).ThenInclude(d => d!.specializationEntity)
            .Include(s => s.statusEntity).Where(s => s.PatientId  != null ).AsQueryable();
        return await bookedSlots.Where(s => s.patientEntity!.UserId == userId).ToListAsync();
    }

    public async Task<bool> DeleteSlot(Guid slotId)
    {
        var slot = await _context.Slots.FirstOrDefaultAsync(s => s.Id == slotId);
        if (slot == null) return false;
        slot.PatientId = null;
        slot.patientEntity =null;
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<List<Slot>> GetDoctorSlots(Guid userId)
    {
        return _context.Slots.Include(s => s.doctorEntity)
            .ThenInclude(d => d!.userEntity).Include(s => s.doctorEntity).ThenInclude(d => d!.specializationEntity)
            .Include(s => s.statusEntity).Include(s =>s.patientEntity).ThenInclude(p => p!.userEntity).Where(s => s.PatientId  != null )
            .Include(s=> s.statusEntity).Where(s => s.doctorEntity!.UserId == userId).ToListAsync();
    }
}