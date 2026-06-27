using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodPressure.Infrastructure.Models;

[Table("BloodPressureReadings")]
public class BloodPressureReadingEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    [Required]
    public int Systolic { get; set; }

    [Required]
    public int Diastolic { get; set; }

    public int? Pulse { get; set; }

    [Required]
    public DateTime RecordedAt { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Foreign key
    [ForeignKey(nameof(UserId))]
    public virtual UserEntity? User { get; set; }
}
