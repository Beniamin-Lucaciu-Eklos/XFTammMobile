using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class DWOContent
    {
        public string RequestId { get; set; }

        public string SupplyPointCode { get; set; }

        public DateTime ExecutionDate { get; set; }

        public RemovalContent Removal { get; set; }

        public InstallationContent Installation { get; set; }

        public string Note { get; set; }

        /// <summary>
        /// Id del documentale, coincide con il requestid del telegestore
        /// </summary>
        public string ExternalId { get; set; }

        public string OperatorExternalId { get; set; }

        public string OperationalUnitExternalId { get; set; }
    }
}
