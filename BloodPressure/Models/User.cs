using System;
using System.Collections.Generic;

namespace BloodPressure.Models;

public partial class User
{
    public Guid UserId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    public int? Gender { get; set; }

    public DateTime? CreatedOn { get; set; }
}
