using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using TUFramework.TerranovaORM;
using TUFramework.TerranovaORM.StringDateTimeModes;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class DbDateTimeFormatExtensions
{
    public static StringDateMode GetStringDateMode(this PropertyInfo pi)
    {
        var attribute = pi.GetCustomAttributes(AbstractionsTypeCache.StringDateAttribute, false).FirstOrDefault() as StringDateAttribute;
        return attribute.Mode;
    }

    public static string GetRetiMaxValue(this StringDateMode stringDateMode)
    {
        string maxDbValue;

        switch (stringDateMode)
        {
            case StringDateMode.yyyy:
                maxDbValue = StringDateTime_yyyy.MAX_VALUE;
                break;

            case StringDateMode.yyyyMM:
                maxDbValue = StringDateTime_yyyyMM.MAX_VALUE;
                break;

            case StringDateMode.yyyyMMdd:
                maxDbValue = StringDateTime_yyyyMMdd.MAX_VALUE;
                break;

            case StringDateMode.yyyyMMddHHmm:
                maxDbValue = StringDateTime_yyyyMMddHHmm.RETI_MAX_VALUE;
                break;

            case StringDateMode.yyyyMMddHHmmss:
                maxDbValue = StringDateTime_yyyyMMddHHmmss.RETI_MAX_VALUE;
                break;

            case StringDateMode.yyyyMMddHHmmssfff:
                maxDbValue = StringDateTime_yyyyMMddHHmmssfff.RETI_MAX_VALUE;
                break;

            default:
                throw new TrnNotSupportedException(stringDateMode.ToString());
        }

        return maxDbValue;
    }

    public static string GetDbValue(this DateTime dtValue, StringDateMode stringDateMode)
    {
        string dbValue;

        switch (stringDateMode)
        {
            case StringDateMode.yyyy:
                dbValue = new StringDateTime_yyyy(dtValue).ToString();
                break;

            case StringDateMode.yyyyMM:
                dbValue = new StringDateTime_yyyyMM(dtValue).ToString();
                break;

            case StringDateMode.yyyyMMdd:
                dbValue = new StringDateTime_yyyyMMdd(dtValue).ToString();
                break;

            case StringDateMode.yyyyMMddHHmm:
                dbValue = new StringDateTime_yyyyMMddHHmm(dtValue).ToString();
                break;

            case StringDateMode.yyyyMMddHHmmss:
                dbValue = new StringDateTime_yyyyMMddHHmmss(dtValue).ToString();
                break;

            case StringDateMode.yyyyMMddHHmmssfff:
                dbValue = new StringDateTime_yyyyMMddHHmmssfff(dtValue).ToString();
                break;

            default:
                throw new TrnNotSupportedException(stringDateMode.ToString());
        }

        return dbValue;
    }

    public static DateTime ParseDbValue(this string dbValue, StringDateMode stringDateMode)
    {
        DateTime dtValue;

        switch (stringDateMode)
        {
            case StringDateMode.yyyy:
                dtValue = (StringDateTime_yyyy)dbValue;
                break;

            case StringDateMode.yyyyMM:
                dtValue = (StringDateTime_yyyyMM)dbValue;
                break;

            case StringDateMode.yyyyMMdd:
                dtValue = (StringDateTime_yyyyMMdd)dbValue;
                break;

            case StringDateMode.yyyyMMddHHmm:
                dtValue = (StringDateTime_yyyyMMddHHmm)dbValue;
                break;

            case StringDateMode.yyyyMMddHHmmss:
                dtValue = (StringDateTime_yyyyMMddHHmmss)dbValue;
                break;

            case StringDateMode.yyyyMMddHHmmssfff:
                dtValue = (StringDateTime_yyyyMMddHHmmssfff)dbValue;
                break;

            default:
                throw new TrnNotSupportedException(stringDateMode.ToString());
        }

        return dtValue;
    }

    public static DateTime? TryParseDbValue(this string dbValue, StringDateMode stringDateMode)
    {
        try
        {
            return dbValue.ParseDbValue(stringDateMode);
        }
        catch
        {
            return null;
        }
    }
}