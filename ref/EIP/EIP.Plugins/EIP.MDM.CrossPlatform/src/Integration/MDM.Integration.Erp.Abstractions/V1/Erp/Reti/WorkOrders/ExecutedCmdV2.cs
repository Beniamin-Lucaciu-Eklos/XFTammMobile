using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class ExecutedCmdV2
    {
        public string RequestId { get; set; }

        public string Esito { get; set; }

        public string CausaleEsitoNegativo { get; set; }

        public DateTime? DataEsecuzione { get; set; }

        public DateTime? DataLettura { get; set; }

        public string StatoMisuratore { get; set; }

        public List<ExecutedReadingV1> Letture { get; set; }

        /// <summary>
        /// Id del documentale, coincide con il requestid (hestkt) del comando
        /// </summary>
        public string ExternalId { get; set; }

        public RemovalContent Removal { get; set; }

        public InstallationContent Installation { get; set; }

        public string OperatorExternalId { get; set; }

        public string OperationalUnitExternalId { get; set; }
    }
}