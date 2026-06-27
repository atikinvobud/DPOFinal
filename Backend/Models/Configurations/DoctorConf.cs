using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Models.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.HasKey(d => d.Id);

        builder.HasOne(d => d.userEntity)
            .WithOne(u => u.Doctor)
            .HasForeignKey<Doctor>(d => d.UserId);
        
        builder.HasOne(d => d.specializationEntity)
            .WithMany(s => s.doctorEntities)
            .HasForeignKey(d => d.SpecializationId);
        
        builder.HasMany(d => d.slotsEntity)
            .WithOne(s => s.doctorEntity);
        
        builder.HasMany(d => d.doctorSchedulesEntities)
            .WithOne(ds => ds.doctorEntity);
    }
}