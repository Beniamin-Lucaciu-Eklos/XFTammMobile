using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MELEX
{
    [ExcludeFromCodeCoverage]
    public class MELEX
    {
        /// <summary>
        /// Codice azienda
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Chiave utenza UTE
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Servizio
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Tipologia: V=Autolettura Venditore, O=Ordine, E=Sistema lettura Esterno, D=Distributore, L=Esiti Autoletture
        /// </summary>
        public string FTY { get; set; }

        /// <summary>
        /// Stato Processo: X ingresso, Z Non acquisibili, V	 validazione, P Pronte, E processate
        /// </summary>
        public string FSP { get; set; }

        /// <summary>
        /// Valore: X da calcolare, se FSP = 'V' : P Plausibile, V Verifica, ecc..
        /// </summary>
        public string FVA { get; set; }

        /// <summary>
        /// Esito: X non definito, A Validata, K respinta, N Annullata
        /// </summary>
        public string FSE { get; set; }

        /// <summary>
        /// Data lettura/passaggio
        /// </summary>
        [StringDate(8)]
        public DateTime DLE { get; set; }

        /// <summary>
        /// Ora lettura hhmmss (ss opzionale)
        /// </summary>
        public string HLE { get; set; }

        /// <summary>
        /// Lettura: E eseguita, N non eseguita
        /// </summary>
        public string FLE { get; set; }

        /// <summary>
        /// Letture in errore
        /// </summary>
        public double? L11 { get; set; }

        /// <summary>
        /// Lettura misurata
        /// </summary>
        public double? L31 { get; set; }

        /// <summary>
        /// Lettura ripetuta
        /// </summary>
        public double? L32 { get; set; }

        /// <summary>
        /// Lettura corretta
        /// </summary>
        public double? L33 { get; set; }

        /// <summary>
        /// Codice PDR/POD/PDP
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Matricola contatore oppure '*' se non rilevata
        /// </summary>
        public string CODMIS { get; set; }

        /// <summary>
        /// Utente ultima modifica
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Data/Ora ultima modifica
        /// </summary>
        [StringDate(12)]
        public DateTime? UPD { get; set; }

        /// <summary>
        /// Data Ora Inserimento
        /// </summary>
        [StringDate(12)]
        public DateTime? UID { get; set; }

        /// <summary>
        /// R = RetiAMM, I Amm IBM, M Modulo Misura, C per contatto vendita
        /// </summary>
        public string TOL { get; set; }

        /// <summary>
        /// Data ricezione in TAMM
        /// </summary>
        [StringDate(8)]
        public DateTime? DRI { get; set; }

        public string NTL { get; set; }

        /// <summary>
        /// X se lettura immissione
        /// </summary>
        public string XUO { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(IDN), IDN)
                .AddIf(() => nameof(KS), KS.GetDbValue(), () => $"{KS}")
                .AddIf(() => nameof(DLE), DLE.GetDbValue(StringDateMode.yyyyMMddHHmm), () => $"{DLE}")
                .Add(nameof(HLE), HLE)
                .AddIf(() => nameof(DRI), DRI.Value.GetDbValue(StringDateMode.yyyyMMddHHmm), () => $"{DRI}")
                .Add(nameof(L11), L11)
                .Add(nameof(L31), L31)
                .Add(nameof(L32), L32)
                .Add(nameof(L33), L33)
                .Add(nameof(CODUTE), CODUTE)
                .Add(nameof(CODMIS), CODMIS)
                .Add(nameof(UPS), UPS)
                .Add(nameof(UPD), UPD)
                .Add(nameof(UID), UID)
                .Add(nameof(TOL), TOL)
                .Add(nameof(XUO), XUO);
        }
    }
}