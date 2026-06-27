using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Models.Configurations;

public class SlotConfiguration : IEntityTypeConfiguration<Slot>
{
    public void Configure(EntityTypeBuilder<Slot> builder)
    {
        builder.HasKey(s => s.Id);

        builder.HasOne(s => s.patientEntity)
            .WithMany(p => p.slotsEntities)
            .HasForeignKey(s => s.PatientId);

        builder.HasOne(s => s.doctorEntity)
            .WithMany(d => d.slotsEntity)
            .HasForeignKey(s => s.DoctorId);

        builder.HasOne(s => s.statusEntity)
            .WithMany(st => st.slotEntities)
            .HasForeignKey(s => s.StatusId);
        
        builder.HasMany(s => s.notificationsEntities)
            .WithOne(n => n.slotEntity);

        builder.HasMany(s => s.slotMedicinesEntity)
            .WithOne(sm => sm.slotEntity);
        builder.Property(x => x.TimeOfStart).HasColumnType("timestamp without time zone");
    }
}