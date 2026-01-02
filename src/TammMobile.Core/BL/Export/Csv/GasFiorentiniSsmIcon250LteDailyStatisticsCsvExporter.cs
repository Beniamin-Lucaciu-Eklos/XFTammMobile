using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using static System.FormattableString;

namespace TammMobile.Core.BL.Export.Csv
{
    public class GasFiorentiniSsmIcon250LteDailyStatisticsCsvExporter : DeviceDataCsvExporter<DeviceMeasure, DeviceMeasureStatisticsSearchResultDescriptor>
    {
        public GasFiorentiniSsmIcon250LteDailyStatisticsCsvExporter(ITMContext context)
            : base(context, CsvExportingConstants.DailyStatisticsExportDataType)
        {
        }

        protected override async Task OnExportAsync(List<DeviceMeasureStatisticsSearchResultDescriptor> data)
        {
            data = data ?? throw new ArgumentNullException(nameof(data));

            using (StreamWriter sw = new StreamWriter(ExportPathFileName, false, Encoding.UTF8))
            {
                List<string> properties = new List<string>
                {
                    ResourcesHelper.GetResourceString("Exporter_SerialNumber", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_Timestamp", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Pressure_avg", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Pressure_std", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Pressure_max", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Pressure_min", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Temperature_avg", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Temperature_std", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Temperature_max", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Temperature_min", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Flowrate_avg", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Flowrate_std", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Flowrate_max", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Flowrate_min", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_up_avg", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_up_std", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_up_max", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_up_min", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_down_avg", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_down_std", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_down_max", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Gain_down_min", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Speed_of_sound_avg", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Speed_of_sound_std", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Speed_of_sound_max", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Speed_of_sound_min", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Umu_error", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileStatisticsForSSMIcon250Lte_Flowrate_max_timestamp", CultureInfo),
                };

                var header = properties.Aggregate((a, b) => $"{a}{Delimiter}{b}");
                await sw.WriteLineAsync(header).ConfigureAwait(false);

                foreach (var descriptor in data)
                {
                    var exportItem = new List<string>
                    {
                        GetMdmSerialNumber(),
                        FormatDateTime( descriptor.Timestamp),
                        Invariant($"{descriptor.Statistics.Pressure_avg}"),
                        Invariant($"{descriptor.Statistics.Pressure_std}"),
                        Invariant($"{descriptor.Statistics.Pressure_max}"),
                        Invariant($"{descriptor.Statistics.Pressure_min}"),
                        Invariant($"{descriptor.Statistics.Temperature_avg}"),
                        Invariant($"{descriptor.Statistics.Temperature_std}"),
                        Invariant($"{descriptor.Statistics.Temperature_max}"),
                        Invariant($"{descriptor.Statistics.Temperature_min}"),
                        Invariant($"{descriptor.Statistics.Flowrate_avg}"),
                        Invariant($"{descriptor.Statistics.Flowrate_std}"),
                        Invariant($"{descriptor.Statistics.Flowrate_max}"),
                        Invariant($"{descriptor.Statistics.Flowrate_min}"),
                        Invariant($"{descriptor.Statistics.Gain_up_avg}"),
                        Invariant($"{descriptor.Statistics.Gain_up_std}"),
                        Invariant($"{descriptor.Statistics.Gain_up_max}"),
                        Invariant($"{descriptor.Statistics.Gain_up_min}"),
                        Invariant($"{descriptor.Statistics.Gain_down_avg}"),
                        Invariant($"{descriptor.Statistics.Gain_down_std}"),
                        Invariant($"{descriptor.Statistics.Gain_down_max}"),
                        Invariant($"{descriptor.Statistics.Gain_down_min}"),
                        Invariant($"{descriptor.Statistics.Speed_of_sound_avg}"),
                        Invariant($"{descriptor.Statistics.Speed_of_sound_std}"),
                        Invariant($"{descriptor.Statistics.Speed_of_sound_max}"),
                        Invariant($"{descriptor.Statistics.Speed_of_sound_min}"),
                        Invariant($"{descriptor.Statistics.Umu_error}"),
                        descriptor.Statistics.Flowrate_max_timestamp.AsFormattedDateString(CultureInfo.InvariantCulture)
                    };

                    var row = exportItem.Aggregate((a, b) => $"{a}{Delimiter}{b}");
                    await sw.WriteLineAsync(row).ConfigureAwait(false);
                }
            }
        }
    }
}
