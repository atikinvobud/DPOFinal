using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Models.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.HasOne(u => u.refreshTokenEntity)
            .WithOne(rt=> rt.userEntity);

        builder.HasOne(u => u.Patient)
            .WithOne(p=> p.userEntity);
        
        builder.HasOne(u => u.Doctor)
            .WithOne(d => d.userEntity);

        builder.HasOne(u => u.Admin)
            .WithOne(a => a.userEntity);           
    }
}