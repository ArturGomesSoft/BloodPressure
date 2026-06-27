using BloodPressure.Infrastructure.Converters;
using BloodPressure.Infrastructure.Models;
using BloodPressure.Infrastructure.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodPressure.Infrastructure.EntityConfiguration;

public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(x => x.UserId);
        builder.Property(x => x.UserId).HasColumnName("UserId");
        builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(100);
        builder.Property(x => x.DateOfBirth).HasColumnName("DateOfBirth");
        builder.Property(x => x.Gender).HasColumnName("Gender")
            .HasDefaultValue(EnumGender.Unknown)
            .HasConversion(new GenderValueConverter());
        builder.Property(x => x.CreatedOn).HasColumnName("CreatedOn");

    }


}