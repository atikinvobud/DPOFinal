using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Models.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasOne(p =>p.userEntity)
            .WithOne(u => u.Patient)
            .HasForeignKey<Patient>(p => p.UserId);
        
        builder.HasMany(p => p.slotsEntities)
            .WithOne(s => s.patientEntity);
    }
}