using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders.PerformanceNotification
{
    public enum Esito
    {
        Positivo = 0,
        Negativo = 1
    }

    [ExcludeFromCodeCoverage]
    public class Performance
    {
        /// <summary>
        /// Id che MDM restituisce a MDMW
        /// </summary>
        public string IDMDM { get; set; }

        public string CodicePOD { get; set; }

        public string MatricolaMisuratore { get; set; }

        /// <summary>
        /// Casuale in chiaro che MDMW invia a MDM.ExternalActivityCode
        /// </summary>
        public string Causale { get; set; }

        public Esito Esito { get; set; }

        /// <summary>
        /// Qui ci va messa la data ora che MDMW invia come StartDate del comando
        /// </summary>
        public DateTime DataInizioValiditaComando { get; set; }

        /// <summary>
        /// In caso di Esito Positivo, la data è obbligatoria: indicare data ora di esecuzione del comando. Altrimenti null.
        /// </summary>
        public DateTime? DataEsecuzione { get; set; }
    };


}
