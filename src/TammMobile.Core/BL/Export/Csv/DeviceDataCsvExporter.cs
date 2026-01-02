using System;
using System.IO;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using static System.FormattableString;

namespace TammMobile.Core.BL.Export
{
    public abstract class DeviceDataCsvExporter<TDto, TDescriptor> : DeviceDataExporter<TDto, TDescriptor>
        where TDescriptor : DeviceSearchResultDescriptor, new()
    {
        protected DeviceDataCsvExporter(ITMContext context, string exportingDataType)
            : base(context)
        {
            ExportingDataType = exportingDataType;
        }

        protected override string FileExtension => ".csv";

        public string Delimiter { get; set; } = ";";

        protected override string OnBuildPathFileName()
        {
            var device = Context.Stage.Device;
            var exportPath = EnsureExportPath();
            var filePathBuilder = new TrnStringBuilder()
                                        .Separator("_")
                                        .Add(device.SerialNumber.Value)
                                        .Add(ExportingDataType)
                                        .Add(device.Model.Kind.GetDbValue())
                                        .Add(Invariant($"{DateTime.Now:yyyyMMdd.HH.mm}"));

            var pathFileName = Path.Combine(exportPath, $"{filePathBuilder}{FileExtension}");
            return pathFileName;
        }

        protected string ExportingDataType { get; }
    }
}
