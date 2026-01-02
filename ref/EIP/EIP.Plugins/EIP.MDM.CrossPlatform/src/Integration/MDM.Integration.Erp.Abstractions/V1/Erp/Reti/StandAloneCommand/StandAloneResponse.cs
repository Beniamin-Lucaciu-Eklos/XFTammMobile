using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.StandAloneCommand
{
    [ExcludeFromCodeCoverage]
    public class StandAloneResponse
    {
        public string RequestId { get; set; }

        public string Esito { get; set; }

        public string CausaleEsitoNegativo { get; set; }

        public string TipoRisposta { get; set; }

        public string Raw { get; set; }
    }
}
