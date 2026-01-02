using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.BL.Export.Csv;
using TammMobile.Core.Devices;
using static System.FormattableString;

namespace TammMobile.Core.BL.Export
{
    public class DeviceDataQuarterHourlyTraceCsvExporter : DeviceDataCsvExporter<DeviceMeasure, DeviceTraceSearchResultDescriptor>
    {
        public DeviceDataQuarterHourlyTraceCsvExporter(ITMContext context)
            : base(context, CsvExportingConstants.QuarterHourlyTracesExportDataType)
        {
        }

        protected override async Task OnExportAsync(List<DeviceTraceSearchResultDescriptor> data)
        {
            data = data ?? throw new ArgumentNullException(nameof(data));

            using (StreamWriter sw = new StreamWriter(ExportPathFileName))
            {
                List<string> properties = new List<string>
                {
                    Resources.ResourcesHelper.GetResourceString("Exporter_SerialNumber"),
                    Resources.ResourcesHelper.GetResourceString("Exporter_RemoteReadingId"),
                    Resources.ResourcesHelper.GetResourceString("Exporter_MeasureKind"),
                    Resources.ResourcesHelper.GetResourceString("Exporter_UnitOfMeasure"),
                    Resources.ResourcesHelper.GetResourceString("Exporter_Timestamp"),
                };

                for (int hour = 0; hour <= 25; hour++)
                {
                    int start = hour == 0 ? 15 : 0;
                    int end = hour == 25 ? 0 : 45;
                    for (int minute = start; minute <= end; minute += 15)
                    {
                        properties.Add($"{hour:00}:{minute:00}");
                        properties.Add($"{Resources.ResourcesHelper.GetResourceString("Exporter_MeasureValidity")} {hour:00}:{minute:00}");
                    }
                }

                var header = properties.Aggregate((a, b) => $"{a}{Delimiter}{b}");
                await sw.WriteLineAsync(header).ConfigureAwait(false);

                var exportItems = new List<List<string>>();

                foreach (var descriptor in data)
                {
                    var exportItem = new List<string>
                    {
                        GetMdmSerialNumber(),
                        GetRemoteReadingId(),
                        Resources.ResourcesHelper.GetLocalizedDBDescription(descriptor.MeasureKind, CultureInfo),
                        descriptor.UnitOfMeasure.ToString(),
                        FormatDateTime(descriptor.Timestamp),
                    };

                    foreach (DeviceMeasureSampleMainInfo sample in descriptor.TraceSamples)
                    {
                        exportItem.Add(Invariant($"{sample.Value}"));
                        exportItem.Add(Resources.ResourcesHelper.GetLocalizedDBDescription(sample.Validity, CultureInfo));
                    }

                    var row = exportItem.Aggregate((a, b) => $"{a}{Delimiter}{b}");
                    await sw.WriteLineAsync(row).ConfigureAwait(false);
                }
            }
        }
    }
}
