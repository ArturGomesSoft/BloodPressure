using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace BloodPressure.Infrastructure.Models;

public class BloodPressureContext : DbContext
{
    public BloodPressureContext()
    {
    }

    public BloodPressureContext(DbContextOptions<BloodPressureContext> options)
        : base(options)
    {
    }

    public virtual DbSet<UserEntity> Users { get; set; }

    public virtual DbSet<PatientEntity> Patients { get; set; }

    public virtual DbSet<BloodPressureReadingEntity> BloodPressureReadings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }

}
