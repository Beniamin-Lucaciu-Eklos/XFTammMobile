using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.BL.Export.Csv;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using static System.FormattableString;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Core.BL.Export
{
    public class ElectricDeviceDataBillingPeriodTotalizerCsvExporter : DeviceDataCsvExporter<DeviceMeasure, DeviceTotalizersSearchResultDescriptor>
    {
        public ElectricDeviceDataBillingPeriodTotalizerCsvExporter(ITMContext context)
            : base(context, CsvExportingConstants.BillingPeriodTotalizersExportDataType)
        {
        }

        protected override async Task OnExportAsync(List<DeviceTotalizersSearchResultDescriptor> data)
        {
            data = data ?? throw new ArgumentNullException(nameof(data));

            using (StreamWriter sw = new StreamWriter(ExportPathFileName))
            {
                List<string> properties = new List<string>
                {
                    ClientResources.GetResourceString("Exporter_SerialNumber",CultureInfo),
                    ClientResources.GetResourceString("Exporter_RemoteReadingId",CultureInfo),
                    ClientResources.GetResourceString("Exporter_MeasureKind",CultureInfo),
                    ClientResources.GetResourceString("Exporter_UnitOfMeasure",CultureInfo),
                    ClientResources.GetResourceString("Exporter_Timestamp", CultureInfo),
                    ClientResources.GetResourceString("Exporter_MeasureValidity", CultureInfo),
                    ClientResources.GetResourceString("Exporter_Totalizer_Value",CultureInfo),
                    string.Format(ClientResources.GetResourceString("Exporter_MeasureTariff_Mask", CultureInfo),1),
                    string.Format(ClientResources.GetResourceString("Exporter_MeasureTariff_Mask", CultureInfo),2),
                    string.Format(ClientResources.GetResourceString("Exporter_MeasureTariff_Mask", CultureInfo),3),
                    string.Format(ClientResources.GetResourceString("Exporter_MeasureTariff_Mask", CultureInfo),4),
                    string.Format(ClientResources.GetResourceString("Exporter_MeasureTariff_Mask", CultureInfo),5),
                    string.Format(ClientResources.GetResourceString("Exporter_MeasureTariff_Mask", CultureInfo),6)
                };

                var header = properties.Aggregate((a, b) => $"{a}{Delimiter}{b}");
                await sw.WriteLineAsync(header).ConfigureAwait(false);

                var exportItems = new List<List<string>>();

                foreach (var descriptor in data)
                {
                    if (descriptor.Totalizers.IsNullOrEmpty())
                        continue;

                    string validityDescription = ClientResources.GetLocalizedDBDescription(descriptor.Totalizers.First().Validity, CultureInfo);

                    string measureKindPrefix = descriptor.Representation == DeviceMeasureRepresentation.Max ? "Max " : null;
                    var exportItem = new List<string>
                    {
                        GetMdmSerialNumber(),
                        GetRemoteReadingId(),
                        $"{measureKindPrefix}{ClientResources.GetLocalizedDBDescription(descriptor.MeasureKind, CultureInfo)}",
                        descriptor.UnitOfMeasure.ToString(),
                        FormatDateTime(descriptor.Timestamp),
                        validityDescription
                    };

                    exportItem.Add(Invariant($"{descriptor.Totalizers.FirstOrDefault(x => x.Tariff == DeviceMeasureTariff.All)?.Value}"));
                    exportItem.Add(Invariant($"{descriptor.Totalizers.FirstOrDefault(x => x.Tariff == DeviceMeasureTariff.T1)?.Value}"));
                    exportItem.Add(Invariant($"{descriptor.Totalizers.FirstOrDefault(x => x.Tariff == DeviceMeasureTariff.T2)?.Value}"));
                    exportItem.Add(Invariant($"{descriptor.Totalizers.FirstOrDefault(x => x.Tariff == DeviceMeasureTariff.T3)?.Value}"));
                    exportItem.Add(Invariant($"{descriptor.Totalizers.FirstOrDefault(x => x.Tariff == DeviceMeasureTariff.T4)?.Value}"));
                    exportItem.Add(Invariant($"{descriptor.Totalizers.FirstOrDefault(x => x.Tariff == DeviceMeasureTariff.T5)?.Value}"));
                    exportItem.Add(Invariant($"{descriptor.Totalizers.FirstOrDefault(x => x.Tariff == DeviceMeasureTariff.T6)?.Value}"));

                    var row = exportItem.Aggregate((a, b) => $"{a}{Delimiter}{b}");
                    await sw.WriteLineAsync(row).ConfigureAwait(false);
                }
            }
        }
    }
}