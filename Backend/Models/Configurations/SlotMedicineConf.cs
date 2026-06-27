using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Models.Configurations;

public class SlotMedicineConfiguration : IEntityTypeConfiguration<SlotMedicine>
{
    public void Configure(EntityTypeBuilder<SlotMedicine> builder)
    {
        builder.HasKey(sm => sm.Id);

        builder.HasOne(sm => sm.slotEntity)
            .WithMany(s => s.slotMedicinesEntity)
            .HasForeignKey(sm => sm.SlotId);
        
        builder.HasOne(sm => sm.medicineEntity)
            .WithMany(m => m.slotMedicinesEntity)
            .HasForeignKey(sm => sm.MedicineId);
    }
}