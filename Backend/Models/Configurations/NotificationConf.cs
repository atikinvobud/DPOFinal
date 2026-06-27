using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Models.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey( n=> n.Id);

        builder.HasOne(n => n.slotEntity)
            .WithMany(s => s.notificationsEntities)
            .HasForeignKey(n => n.SlotId);
    }
}