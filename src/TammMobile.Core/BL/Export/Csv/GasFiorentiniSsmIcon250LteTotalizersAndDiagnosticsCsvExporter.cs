using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.BL.Export.Csv
{
    public class GasFiorentiniSsmIcon250LteTotalizersAndDiagnosticsCsvExporter : DeviceDataCsvExporter<DeviceMeasure, DeviceTotalizersSearchResultDescriptor>
    {
        public GasFiorentiniSsmIcon250LteTotalizersAndDiagnosticsCsvExporter(ITMContext context)
            : base(context, CsvExportingConstants.DailyTotalizersExportDataType)
        {
        }

        protected override async Task OnExportAsync(List<DeviceTotalizersSearchResultDescriptor> data)
        {
            data = data ?? throw new ArgumentNullException(nameof(data));

            using (StreamWriter sw = new StreamWriter(ExportPathFileName, false, Encoding.UTF8))
            {
                List<string> properties = new List<string>
                {
                    ResourcesHelper.GetResourceString("Exporter_SerialNumber", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_Timestamp", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileSSMIcon250Lte_VB", CultureInfo),
                    ResourcesHelper.GetResourceString("Exporter_DailyLoadProfileSSMIcon250Lte_VE", CultureInfo),

                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.ClockSynchronizationFailed, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.MetrologicalEventLogComplete, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.MeasurementAlgorithmInError, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.OverOrReverseFlow, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.MemoryError, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.UNITSDeviceStatusModified, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelCritical, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.TamperingDetected, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.AirInGasPipe, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.ValveErrorClosing, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.ClockSynchronizationOngoing, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.PressureOutOfRange, CultureInfo),
                    Context.Resources.GetConstantResource(CurrentDiagnosticsValue.EarthquakeEvent, CultureInfo),
                };

                var header = properties.Aggregate((a, b) => $"{a}{Delimiter}{b}");
                await sw.WriteLineAsync(header).ConfigureAwait(false);

                foreach (var descriptor in data)
                {
                    if (descriptor.Totalizers.IsNullOrEmpty())
                        continue;

                    List<string> diagnosticsValues = BuildDiagnosticsValues(descriptor);

                    var exportItem = new List<string>
                    {
                        GetMdmSerialNumber(),
                        FormatDateTime(descriptor.Timestamp),
                        descriptor.Totalizers[0].Value.ToString(),
                        descriptor.Totalizers[1].Value.ToString(),
                        diagnosticsValues[0],
                        diagnosticsValues[1],
                        diagnosticsValues[2],
                        diagnosticsValues[3],
                        diagnosticsValues[4],
                        diagnosticsValues[5],
                        diagnosticsValues[6],
                        diagnosticsValues[7],
                        diagnosticsValues[8],
                        diagnosticsValues[9],
                        diagnosticsValues[10],
                        diagnosticsValues[11],
                        diagnosticsValues[12],
                        diagnosticsValues[13],
                        diagnosticsValues[14],
                        diagnosticsValues[15],
                    };

                    var row = exportItem.Aggregate((a, b) => $"{a}{Delimiter}{b}");
                    await sw.WriteLineAsync(row).ConfigureAwait(false);
                }
            }
        }

        private List<string> BuildDiagnosticsValues(DeviceTotalizersSearchResultDescriptor descriptor)
        {
            var diagnosticsValues = new List<string>();

            string isActiveDescription = ResourcesHelper.GetResourceString("DiagnosticsFlagIsActive", CultureInfo);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.OverOrReverseFlow))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.MemoryError))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.UNITSDeviceStatusModified))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.BatteryLevelCritical))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.TamperingDetected))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.AirInGasPipe))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.ValveErrorClosing))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationOngoing))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.PressureOutOfRange))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            if (descriptor.Diagnostics.GetFlag(CurrentDiagnosticsValue.EarthquakeEvent))
                diagnosticsValues.Add(isActiveDescription);
            else
                diagnosticsValues.Add(null);

            return diagnosticsValues;
        }
    }
}
