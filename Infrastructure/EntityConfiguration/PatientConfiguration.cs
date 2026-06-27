using BloodPressure.Infrastructure.Converters;
using BloodPressure.Infrastructure.Models;
using BloodPressure.Infrastructure.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodPressure.Infrastructure.EntityConfiguration;

public class PatientConfiguration : IEntityTypeConfiguration<PatientEntity>
{
    public void Configure(EntityTypeBuilder<PatientEntity> builder)
    {
        builder.ToTable("Patients");
        builder.HasKey(x => x.PatientId);
        builder.Property(x => x.PatientId).HasColumnName("PatientId");
        builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(100);
        builder.Property(x => x.Address1).HasColumnName("Address1").HasMaxLength(100);
        builder.Property(x => x.Address2).HasColumnName("Address2").HasMaxLength(100);
        builder.Property(x => x.DateOfBirth).HasColumnName("DateOfBirth");
        builder.Property(x => x.Gender).HasColumnName("Gender")
            .HasDefaultValue(EnumGender.Other)
            .HasConversion(new GenderValueConverter());
        builder.Property(x => x.CreatedOn).HasColumnName("CreatedOn");
        builder.Property(x => x.CreatedBy).HasColumnName("CreatedBy");
        builder.Property(x => x.Weight).HasColumnName("Weight");
        builder.Property(x => x.Height).HasColumnName("Height");
    }
}
