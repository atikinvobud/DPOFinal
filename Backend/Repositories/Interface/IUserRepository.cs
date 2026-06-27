using Backend.DTOs;
using Backend.Models.Entities;

namespace Backend.Repositories;

public interface IUSerRepository
{
    Task<Doctor?> ExistDoctor(Guid doctroId);
    Task<Doctor?> ExistDoctorUserId(Guid doctorId);
    Task<Guid?> CreateUser(User user);
    Task<User?> GetUser(Guid id);
    Task<User?> GetUserByEmail(string email);
    Task<User?> GetUserByLogin(string login);
    Task<List<User>> GetAllUsers();
    Task<bool> ExistsUser(string email);
    Task CreatePatient(Patient patient);
    Task CreateDoctor(Doctor doctor);
    Task CreateAdmin(Admin admin);
    Task Update();
    Task UpdateUser(User user,string password);
    Task<Guid?> GetPatientId(Guid userId);
    Task<User?> GetUserInfo(Guid userId);
}