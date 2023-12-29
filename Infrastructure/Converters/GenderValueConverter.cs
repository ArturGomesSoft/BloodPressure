using BloodPressure.Infrastructure.Shared;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodPressure.Infrastructure.Converters;

public class GenderValueConverter : ValueConverter<EnumGender, int>
{

    public GenderValueConverter(ConverterMappingHints? mappingHints = null)
       : base(
           v => ConvertToProvider(v),
           v => ConvertFromProvider(v),
           mappingHints)
    {
    }

    private static new int ConvertToProvider(EnumGender value)
    {
        return (int)value;
    }

    private static new EnumGender ConvertFromProvider(int value)
    {
        if(Enum.IsDefined(typeof(EnumGender), value))
        {
            return (EnumGender)value;
        }
        else
        {
            return EnumGender.Unknown;
        }
    }

}
