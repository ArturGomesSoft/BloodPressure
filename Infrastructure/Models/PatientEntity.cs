using BloodPressure.Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodPressure.Infrastructure.Models;

public class PatientEntity
{
    public Guid PatientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public EnumGender Gender { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public DateTime CreatedOn { get; set; }
    public Guid? CreatedBy { get; set; }
    public float? Weight { get; set; }
    public float? Height { get; set; }
}
