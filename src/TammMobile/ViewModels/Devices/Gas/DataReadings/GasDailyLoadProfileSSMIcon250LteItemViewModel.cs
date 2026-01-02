using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.ViewModels.Devices.Gas.DataReadings
{
    public class GasDailyLoadProfileSSMIcon250LteItemViewModel
    {
        public DateTime LocalDateTime { get; set; }

        public string LocalTimeDescription
        {
            get { return LocalDateTime.AsFormattedDateTimeString(CultureInfo.CurrentCulture.GetDateTimeWithoutSecondsFormat()); }
        }

        public string VBDescription { get; set; }

        public string VEDescription { get; set; }

        public bool IsAnyCurrentDiagnosticsEnabled { get; set; }
        public string CurrentDiagnosticsFlagsDescription { get; protected set; }

        public void SetCurrentDiagnosticsFlags(CurrentDiagnosticsFlags diagnosticsFlags)
        {
            IsAnyCurrentDiagnosticsEnabled = diagnosticsFlags?.Values?.Any(x => x == true) ?? false;

            if (IsAnyCurrentDiagnosticsEnabled)
            {
                var enabledDiagnosticsFlag = diagnosticsFlags.Keys
                    .Where(x => diagnosticsFlags.GetFlag(x) == true)
                    .Select(x => ResourcesHelper.GetLocalizedDBDescription(x));
                CurrentDiagnosticsFlagsDescription = string.Join(Environment.NewLine, enabledDiagnosticsFlag);
            }
        }

        public bool HasDailyLoadProfileStatistics { get; set; }
        public string DailyLoadProfileStatisticsDescription { get; protected set; }

        public void SetDailyStatistics(LoadProfileStatistics statistics)
        {
            HasDailyLoadProfileStatistics = statistics is not null;

            if (HasDailyLoadProfileStatistics)
            {
                var sb = new StringBuilder();

                Func<string, object, string> maskStatistics = (resourceKey, value)
                    => string.Format($"{resourceKey}".GetClientResource(), value);

                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Pressure_avg", statistics.Pressure_avg));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Pressure_std", statistics.Pressure_std));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Pressure_max", statistics.Pressure_max));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Pressure_min", statistics.Pressure_min));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Temperature_avg", statistics.Temperature_avg));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Temperature_std", statistics.Temperature_std));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Temperature_max", statistics.Temperature_max));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Temperature_min", statistics.Temperature_min));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Flowrate_avg", statistics.Flowrate_avg));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Flowrate_std", statistics.Flowrate_std));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Flowrate_max", statistics.Flowrate_max));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Flowrate_min", statistics.Flowrate_min));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_up_avg", statistics.Gain_up_avg));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_up_std", statistics.Gain_up_std));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_up_max", statistics.Gain_up_max));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_up_min", statistics.Gain_up_min));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_down_avg", statistics.Gain_down_avg));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_down_std", statistics.Gain_down_std));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_down_max", statistics.Gain_down_max));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_down_min", statistics.Gain_down_min));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Speed_of_sound_avg", statistics.Speed_of_sound_avg));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Speed_of_sound_std", statistics.Speed_of_sound_std));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Speed_of_sound_max", statistics.Speed_of_sound_max));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Speed_of_sound_min", statistics.Speed_of_sound_min));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Umu_error", statistics.Umu_error));
                sb.AppendLine(maskStatistics("DailyLoadProfileStatisticsForSSMIcon250Lte_Flowrate_max_timestamp", statistics.Flowrate_max_timestamp.FormatAsUIDate()));

                DailyLoadProfileStatisticsDescription = sb.ToString();
            }
        }
    }
}