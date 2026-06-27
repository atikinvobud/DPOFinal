using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Models.Configurations;

public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        builder.HasKey(ds => ds.Id);

        builder.HasOne(ds => ds.doctorEntity)
            .WithMany(d => d.doctorSchedulesEntities)
            .HasForeignKey(ds => ds.DoctorId);
    }
}