using BloodPressure.Infrastructure.Shared;
using System;
using System.Collections.Generic;

namespace BloodPressure.Infrastructure.Models;

public class UserEntity
{
    public Guid UserId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    public EnumGender Gender { get; set; } = EnumGender.Unknown;

    public DateTime? CreatedOn { get; set; }
}


public interface IMyInterface
{
    string GetValue();
}

public class MyInterface : IMyInterface
{
    public string GetValue()
    {
        throw new NotImplementedException();
    }
}