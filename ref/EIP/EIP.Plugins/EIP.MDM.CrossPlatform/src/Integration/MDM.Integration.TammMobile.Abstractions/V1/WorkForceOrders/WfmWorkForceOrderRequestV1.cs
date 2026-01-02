using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    [ExcludeFromCodeCoverage]
    public class WfmWorkForceOrderRequestV1 : ITrnDto
    {
        /// <summary>
        /// Work order External Id
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// device serial number
        /// </summary>
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind? Service { get; set; }

        /// <summary>
        /// work force operator id
        /// </summary>
        public string WorkForceOperatorId { get; set; }

        /// <summary>
        /// Company id
        /// </summary>
        public string CompanyId { get; set; }

        /// <summary>
        /// Note
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Work order result
        /// </summary>
        public byte[] WorkForceResult { get; set; }

        /// <summary>
        /// Work order
        /// </summary>
        public byte[] WorkForceData { get; set; }
    }
}
