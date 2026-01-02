using DBEnum;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class EnumHelper
{
    public static IEnumerable<T> GetConstants<T>()
        where T : struct, IConvertible
    {
        return Enum.GetValues(typeof(T)).Cast<T>();
    }

    public static IList<string> GetDbValues<T>() where T : struct, IConvertible
    {
        var dbValue = DBEnum<T>.GetDBValues();
        return dbValue;
    }
}
