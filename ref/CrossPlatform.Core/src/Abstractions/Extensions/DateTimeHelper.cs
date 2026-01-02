using DBEnum;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class TrnDateTimeHelper
{
    public static TimeZoneInfo GetItalianTimeZoneInfo()
    {
        TimeZoneInfo italianTimeZone = GetTimeZoneInfo("W. Europe Standard Time");
        return italianTimeZone;
    }

    public static TimeZoneInfo GetTimeZoneInfo(string id)
    {
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(id);
        return timeZone;
    }

    public static TimeZoneInfo GetTimeZoneInfo(TrnTimeZone trnTimeZone)
    {
        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(trnTimeZone.GetDbDescription());
        return timeZoneInfo;
    }

    public static TrnTimeZone GetTrnTimeZone(TimeZoneInfo timeZoneInfo)
    {
        var trnTimeZone = DBEnum<TrnTimeZone>.ParseDBDescription(timeZoneInfo.Id);
        return trnTimeZone;
    }
}