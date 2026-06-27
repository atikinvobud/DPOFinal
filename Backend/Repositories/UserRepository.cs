using Backend.Models;
using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories;

public class UserRepository : IUSerRepository
{
    private readonly Context _context;

    public UserRepository(
        Context context)
    {
        _context = context;
    }

    public async Task<Guid?> CreateUser(
        User user)
    {
        await _context.Users
            .AddAsync(user);

        return user.Id;
    }

    public Task<User?> GetUser(
        Guid id)
    {
        return _context.Users
            .FirstOrDefaultAsync(
                x => x.Id == id);
    }

    public Task<User?> GetUserByEmail(
        string email)
    {
        return _context.Users
            .FirstOrDefaultAsync(
                x => x.Email == email);
    }

    public Task<User?> GetUserByLogin(
        string login)
    {
        return _context.Users
            .FirstOrDefaultAsync(
                x => x.Email == login);
    }

    public Task<List<User>>
        GetAllUsers()
    {
        return _context.Users.Include(x => x.Doctor)
            .ToListAsync();
    }

    public Task<bool> ExistsUser(
        string email)
    {
        return _context.Users
            .AnyAsync(
                x => x.Email == email);
    }

    public Task Update()
    {
        return _context.SaveChangesAsync();
    }

    public Task UpdateUser(
        User user,
        string password)
    {
        user.HashPassword =
            password;

        return _context.SaveChangesAsync();
    }
    public async Task CreatePatient(
    Patient patient)
    {
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
    }

    public async Task CreateDoctor(
        Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
    }

    public async Task CreateAdmin(
        Admin admin)
    {
        _context.Admins.Add(admin);
        await _context.SaveChangesAsync();
    }
    public async Task<Doctor?> ExistDoctor(Guid doctorId)
    {
        return await _context.Doctors.FirstOrDefaultAsync(d => d.Id ==doctorId);
    }
    public async Task<Doctor?> ExistDoctorUserId(Guid doctorId)
    {
        return await _context.Doctors.FirstOrDefaultAsync(d => d.UserId ==doctorId);
    }
    public async Task<Guid?> GetPatientId(Guid userId)
    {
        Patient? patient =
            await _context.Patients
                .FirstOrDefaultAsync(
                    p => p.UserId == userId);

        return patient?.Id;
    }

    public async Task<User?> GetUserInfo(Guid userId)
    {
        return await _context.Users.Include(u => u.Patient).FirstOrDefaultAsync(u => u.Id == userId);
    }
}