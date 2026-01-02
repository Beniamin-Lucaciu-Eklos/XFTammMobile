using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceRawDataToExportV1
    {
        public string Id { get; set; }
        public MdmDeviceDataDestinationType Destination { get; set; }
        public string Raw { get; set; }
        public string DataCode { get; set; }
        public DateTime StartDate { get; set; }
        public string Idn { get; set; }
        public string Kse { get; set; }
        public DateTime AcquisitionDate { get; set; }
        public DateTime ReceivingDate { get; set; }
        public DateTime? CommunicationDate { get; set; }
        public MdmExternalDataSource Source { get; set; }
        public MdmDataSourceKind SourceKind { get; set; }
        public string UnitOfMeasure { get; set; }
        public MdmDeviceDataCategory DataCategory { get; set; }
        public string CodUte { get; set; }
        public string CodMse { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(DataCode), DataCode)
                .Add(nameof(Raw), Raw);
        }
    }
}
