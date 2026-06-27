using Backend.Models.Configurations;
using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public class Context : DbContext
{
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<DoctorSchedule> DoctorSchedules { get; set;}
    public DbSet<Medicine> Medicines { get; set;}
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Slot> Slots { get; set; }
    public DbSet<SlotMedicine> SlotMedicines { get; set;}
    public DbSet<Specialization> SlotsSpecialization { get; set; }
    public DbSet<Status> Status { get; set; }
    public DbSet<User> Users { get; set; }

    public Context(DbContextOptions<Context> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new AdminConfiguration());
        builder.ApplyConfiguration(new DoctorConfiguration());
        builder.ApplyConfiguration(new DoctorScheduleConfiguration());
        builder.ApplyConfiguration(new MedicineConfiguration());
        builder.ApplyConfiguration(new NotificationConfiguration());
        builder.ApplyConfiguration(new PatientConfiguration());
        builder.ApplyConfiguration(new RefreshTokenConfiguration());
        builder.ApplyConfiguration(new SlotConfiguration());
        builder.ApplyConfiguration(new SlotMedicineConfiguration());
        builder.ApplyConfiguration(new SpecializationConfiguration());
        builder.ApplyConfiguration(new StatusConfiguration());
        builder.ApplyConfiguration(new UserConfiguration());
    }
}