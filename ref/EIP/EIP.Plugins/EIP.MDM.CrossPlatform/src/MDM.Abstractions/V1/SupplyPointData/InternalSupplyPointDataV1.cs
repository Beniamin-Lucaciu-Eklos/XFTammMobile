using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData
{
    [ExcludeFromCodeCoverage]
    public class InternalSupplyPointDataV1 : InternalSupplyPointRawDataV1
    {
        /// <summary>
        /// Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Period To
        /// </summary>
        public DateTime? PeriodTo { get; set; }

        /// <summary>
        /// Category
        /// </summary>
        public MdmSupplyPointDataCategory Category { get; set; }

        /// <summary>
        /// Kind of data storage
        /// </summary>
        public MdmSupplyPointDataStorageKind StorageKind { get; set; }
    }
}