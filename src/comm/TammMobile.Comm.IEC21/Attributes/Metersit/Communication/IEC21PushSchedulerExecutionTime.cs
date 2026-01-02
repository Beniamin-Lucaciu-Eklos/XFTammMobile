using System;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication;

public class IEC21PushSchedulerExecutionTime
{
    private static string UNDEFINED_VALUE = "FFFFFFFFFFFFFFFF";
    private static string UNDEFINED_VALUE2 = "0000000000000000";
    private string _rawData;

    public IEC21PushSchedulerExecutionTime(PushSchedulerExecutionTime et)
    {
        Initialize(et);
    }

    public IEC21PushSchedulerExecutionTime(string rawData)
    {
        Initialize(rawData);
    }

    public void Initialize(PushSchedulerExecutionTime et)
    {
        if (et?.IsValid() == true)
        {
            ExecutionTime = et;
            IsValid = true;
        }
        else
        {
            IsValid = false;
        }
    }

    public void Initialize(string rawData)
    {
        _rawData = rawData;

        var ignoreCase = StringComparison.InvariantCultureIgnoreCase;

        if (!rawData.IsNullOrEmpty() && rawData.Length == 16 &&
            !UNDEFINED_VALUE.Equals(rawData, ignoreCase) &&
            !UNDEFINED_VALUE2.Equals(rawData, ignoreCase))
        {
            ExecutionTime = new PushSchedulerExecutionTime();

            string date = rawData.Substring(0, 10);
            string time = rawData.Substring(10);

            string year = date.Substring(0, 4);
            string month = date.Substring(4, 2);
            string dayOfMonth = date.Substring(6, 2);
            string dayOfWeek = date.Substring(8, 2);

            SetYear(year);

            SetMonth(month);

            SetDayOfMonth(dayOfMonth);

            SetDayOfWeek(dayOfWeek);

            if (UNDEFINED_VALUE.Substring(10).Equals(time, ignoreCase) || UNDEFINED_VALUE2.Substring(10).Equals(time, ignoreCase))
                ExecutionTime.AwakeningTime = null;
            else
            {
                int hours = time.Substring(0, 2).TryParseHexStringAsInt() ?? 0;
                int minutes = time.Substring(2, 2).TryParseHexStringAsInt() ?? 0;

                if (hours == 24 && minutes == 0)
                {
                    hours = 0;
                }

                TimeSpan? awakeningTime = new TimeSpan(hours, minutes, 0);

                if (awakeningTime.Value.TotalSeconds >= 86400)
                {
                    awakeningTime = null;
                }

                ExecutionTime.AwakeningTime = awakeningTime;
            }

            IsValid = true;
        }
        else
            IsValid = false;
    }

    private void SetDayOfWeek(string dayOfWeek)
    {
        ExecutionTime.DayOfWeek = dayOfWeek switch
        {
            "FF" or "00" => 0,
            "D8" => 8,
            "D7" => 9,
            "D6" => 10,
            "DC" => 11,
            "DE" => 12,
            _ => dayOfWeek.TryParseHexStringAsUInt()
        };
    }

    private void SetDayOfMonth(string dayOfMonth)
    {
        ExecutionTime.DayOfMonth = dayOfMonth switch
        {
            "FF" or "00" => 0,
            "FD" => 32,
            "FE" => 33,
            _ => dayOfMonth.TryParseHexStringAsUInt()
        };
    }

    private void SetMonth(string month)
    {
        ExecutionTime.Month = month switch
        {
            "FF" or "00" => 0,
            "FD" => 14,
            "FE" => 13,
            _ => month.TryParseHexStringAsUInt()
        };
    }

    private void SetYear(string year)
    {
        ExecutionTime.Year = year switch
        {
            "0000" or "FFFF" => 0,
            _ => year.TryParseHexStringAsUInt() // TODO [Remira]: original parameter was 'date', not year
        };
    }

    public static string GetDate(uint year, uint month, uint dayOfMonth, uint dayOfWeek)
    {
        string yearStr = "FFFF";
        string monthStr = "FF";
        string dayOfMonthStr = "FF";
        string dayOfWeekStr = "FF";

        if (year != 0)
            yearStr = year.ToHexString().PadLeft(4, '0');

        monthStr = month switch
        {
            0 => "FF",
            14 => "FD",
            13 => "FE",
            _ => month.ToHexString().PadLeft(2, '0')
        };

        dayOfMonthStr = dayOfMonth switch
        {
            0 => "FF",
            32 => "FD",
            33 => "FE",
            _ => dayOfMonthStr = dayOfMonth.ToHexString().PadLeft(2, '0')
        };

        dayOfWeekStr = dayOfWeek switch
        {
            0 => "FF",
            8 => "D8",
            9 => "D7",
            10 => "D6",
            11 => "DC",
            12 => "DE",
            _ => dayOfWeek.ToHexString().PadLeft(2, '0')
        };

        return String.Concat(yearStr, monthStr, dayOfMonthStr, dayOfWeekStr);
    }

    public string GetStringTypedValue()
    {
        string typedValue;

        if (ExecutionTime != null && ExecutionTime.AwakeningTime is not null)
        {
            string h = ExecutionTime.AwakeningTime.TryPackTimeHHmm().Substring(0, 2).PadLeft(2, '0').ToHexIfNeeded();
            string m = ExecutionTime.AwakeningTime.TryPackTimeHHmm().Substring(2, 2).PadLeft(2, '0').ToHexIfNeeded();

            string tm = string.Concat(h, m).PadRight(6, '0');

            string dt = GetDate(ExecutionTime.Year.Value, ExecutionTime.Month.Value, ExecutionTime.DayOfMonth.Value, ExecutionTime.DayOfWeek.Value);

            typedValue = string.Concat(dt, tm);
        }
        else
            typedValue = UNDEFINED_VALUE2;

        return typedValue;
    }

    public string GetRawValue()
    {
        if (!_rawData.IsNullOrEmpty())
        {
            return _rawData;
        }
        else if (ExecutionTime != null)
        {
            string tm = ExecutionTime.AwakeningTime?.ToString();

            string dt = GetDate(
                ExecutionTime.Year.Value,
                ExecutionTime.Month.Value,
                ExecutionTime.DayOfMonth.Value,
                ExecutionTime.DayOfWeek.Value);

            return dt + tm;
        }
        else
        {
            return "";
        }
    }

    public static PushSchedulerExecutionTime BuildForBillingState(IDeviceValue<PushSchedulerExecutionTime> ov)
    {

        IDeviceValue<PushSchedulerExecutionTime> bv = new TMDeviceValue<PushSchedulerExecutionTime>("PushSchedulerExecutionTime");

        if (ov is not null)
        {
            PushSchedulerExecutionTime scheduler = new PushSchedulerExecutionTime();
            scheduler.Year = 0;
            scheduler.Month = 0;
            scheduler.DayOfMonth = 3;
            scheduler.DayOfWeek = 11;

            scheduler.AwakeningTime = ov.Value.AwakeningTime;
            bv.SetValue(scheduler);
        }

        return bv.Value;
    }

    public bool IsValid { get; private set; }

    public PushSchedulerExecutionTime ExecutionTime { get; private set; }
}
