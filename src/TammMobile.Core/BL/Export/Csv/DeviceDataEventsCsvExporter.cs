using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.BL.Export.Csv;
using TammMobile.Core.Devices;
using static System.FormattableString;

namespace TammMobile.Core.BL.Export
{
    public abstract class DeviceDataEventsCsvExporter : DeviceDataCsvExporter<DeviceEvent, DeviceEventSearchResultDescriptor>
    {
        protected DeviceDataEventsCsvExporter(ITMContext context, string exportingDataType)
            : base(context, exportingDataType)
        {
        }

        protected override async Task OnExportAsync(List<DeviceEventSearchResultDescriptor> data)
        {
            data = data ?? throw new ArgumentNullException(nameof(data));

            using (StreamWriter sw = new StreamWriter(ExportPathFileName, false, Encoding.UTF8))
            {
                List<string> properties = new List<string>
                {
                    Resources.ResourcesHelper.GetResourceString("Exporter_SerialNumber", CultureInfo),
                    Resources.ResourcesHelper.GetResourceString("Exporter_RemoteReadingId", CultureInfo),
                    Resources.ResourcesHelper.GetResourceString("Exporter_Timestamp", CultureInfo),
                    Resources.ResourcesHelper.GetResourceString("Exporter_Event_Description", CultureInfo),
                    Resources.ResourcesHelper.GetResourceString("Exporter_Event_Queue", CultureInfo),
                    Resources.ResourcesHelper.GetResourceString("Exporter_Event_Code", CultureInfo),
                    Resources.ResourcesHelper.GetResourceString("Exporter_Event_MdmValue", CultureInfo),
                };

                var header = properties.Aggregate((a, b) => $"{a}{Delimiter}{b}");
                await sw.WriteLineAsync(header).ConfigureAwait(false);

                foreach (var descriptor in data)
                {
                    var exportItem = new List<string>
                    {
                        GetMdmSerialNumber(),
                        GetRemoteReadingId(),
                        FormatDateTime( descriptor.Timestamp),
                        descriptor.Event.Info.RawDescription,
                        Resources.ResourcesHelper.GetLocalizedDBDescription(descriptor.Event.Info.Queue, CultureInfo),
                        descriptor.Event.Info.RawCode,
                        descriptor.Event.Info.Value is not null? Invariant($"{(int)descriptor.Event.Info.Value}") : null,
                    };

                    var row = exportItem.Aggregate((a, b) => $"{a}{Delimiter}{b}");
                    await sw.WriteLineAsync(row).ConfigureAwait(false);
                }
            }
        }
    }

    public class DeviceDataMetrologicalEventsCsvExporter : DeviceDataEventsCsvExporter
    {
        public DeviceDataMetrologicalEventsCsvExporter(ITMContext context)
            : base(context, CsvExportingConstants.MetrologicalEventsExportDataType)
        {
        }
    }

    public class DeviceDataNonMetrologicalEventsCsvExporter : DeviceDataEventsCsvExporter
    {
        public DeviceDataNonMetrologicalEventsCsvExporter(ITMContext context)
            : base(context, CsvExportingConstants.NonMetrologicalEventsExportDataType)
        {
        }
    }

    public class DeviceDataAlarmEventsCsvExporter : DeviceDataEventsCsvExporter
    {
        public DeviceDataAlarmEventsCsvExporter(ITMContext context)
            : base(context, CsvExportingConstants.AlarmEventsExportDataType)
        {
        }
    }

    public class DeviceDataEarthquakeEventsCsvExporter : DeviceDataEventsCsvExporter
    {
        public DeviceDataEarthquakeEventsCsvExporter(ITMContext context)
            : base(context, CsvExportingConstants.EarthquakeEventsExportDataType)
        {
        }
    }
}
