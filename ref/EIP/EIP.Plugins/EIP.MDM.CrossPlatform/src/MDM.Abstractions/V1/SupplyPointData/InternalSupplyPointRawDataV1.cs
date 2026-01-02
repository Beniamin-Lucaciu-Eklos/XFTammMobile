using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData
{
    [ExcludeFromCodeCoverage]
    public class InternalSupplyPointRawDataV1
    {
        /// <summary>
        /// Company Id
        /// </summary>
        public string CompanyId { get; set; }

        /// <summary>
        /// Supply Point Id
        /// </summary>
        public string SupplyPointId { get; set; }

        /// <summary>
        /// Device Id
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Value   
        /// </summary>
        public string RawValue { get; set; }

        /// <summary>
        /// Period From
        /// </summary>
        public DateTime? PeriodFrom { get; set; }

        /// <summary>
        /// Device Communication Date
        /// </summary>
        public DateTime? DeviceCommunicationDate { get; set; }

        /// <summary>
        /// Receiving Date
        /// </summary>
        public DateTime? ReceivingDate { get; set; }

        /// <summary>
        /// Source
        /// </summary>
        public MdmExternalDataSource Source { get; set; }

        /// <summary>
        /// Data Source kind
        /// </summary>
        public MdmDataSourceKind DataSourceKind { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(SupplyPointId), SupplyPointId)
                .Add(nameof(Code), Code)
                .Add(nameof(RawValue), RawValue);
        }
    }
}