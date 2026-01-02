using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.BL.Export
{
    public abstract class DeviceDataExporter<TDto, TDescriptor>
        where TDescriptor : DeviceSearchResultDescriptor, new()
    {
        protected readonly CultureInfo CultureInfo;

        protected DeviceDataExporter(ITMContext context)
        {
            Context = context;
            CultureInfo = Context.User.GetCultureInfo();
        }

        public Task ExportAsync(List<TDescriptor> data)
        {
            return OnExportAsync(data);
        }

        protected abstract Task OnExportAsync(List<TDescriptor> data);

        protected string GetMdmSerialNumber() => MdmWebApiMappingHelper.DeviceSerialNumberToMdmSerialNumber(Context.Stage.Device.SerialNumber.Value, Context.Stage.Device.Model);

        protected string GetRemoteReadingId() => MdmWebApiMappingHelper.DeviceSerialNumberOrSupplyPointCodeToRemoteReadingId(Context.Stage.Device.SerialNumber.Value, Context.Stage.Device.SupplyPointCode?.Value, Context.Stage.Device.Model);

        protected string FormatDateTime(DateTime value)
        {
            return value.ToString("dd/MM/yyyy HH:mm", CultureInfo);
        }

        protected string EnsureExportPath()
        {
            var exportfullPath = Context.Application.FileStorageOptions.ExportDeviceDataPath;
            Directory.CreateDirectory(exportfullPath);
            return exportfullPath;
        }

        protected abstract string OnBuildPathFileName();

        protected abstract string FileExtension { get; }

        protected ITMContext Context { get; }

        private string _exportFileName;

        public string ExportPathFileName
        {
            get
            {
                if (_exportFileName.IsNullOrWhiteSpace())
                {
                    EnsureExportPath();
                    _exportFileName = OnBuildPathFileName();
                }

                return _exportFileName;
            }
        }
    }
}
