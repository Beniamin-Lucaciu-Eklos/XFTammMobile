using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX
{
    [ExcludeFromCodeCoverage]
    public class M_MSEEX : MSEKEY, ITrnModel
    {
        /// <summary>
        /// Date of last M_XLYCOMD day computation (format yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTXLYCOMD { get; set; }

        /// <summary>
        /// Date of M_PLGMSE computation (format yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTMPLG { get; set; }

        /// <summary>
        /// Check values: 
        /// * Protocol (MSE.PRT)
        /// * Remote reading Id (MSE.IDTLT)
        /// * Disable Clock Synchronization (M_MSEEX.NCLK)
        /// </summary>
        public string VCHECK { get; set; }

        /// <summary>
        /// Hes Protocol code (see XLUT.DL with LUT= PRT)
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// Marker for scheduler processes
        /// </summary>
        public long PTAG { get; set; }

        /// <summary>
        /// Not Clock Synchronization flag (X = Clock synchronization not allowed, null otherwise)
        /// </summary>
        [StringBool()]
        public bool NCLK { get; set; }

        /// <summary>
        /// Date last edit (yyyyMMddHHmms)
        /// </summary>
        public long UPD { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(DTXLYCOMD), DTXLYCOMD)
                .Add(nameof(DTMPLG), DTMPLG)
                .Add(nameof(VCHECK), VCHECK)
                .Add(nameof(PRT), PRT)
                .Add(nameof(PTAG), PTAG)
                .Add(nameof(UPD), UPD);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_MSEEX_CLS_CAT : MSEKEY, ITrnModel
    {
        /// <summary>
        /// Meter size class. It depends on the service.
        /// For the Electric service: MTM.TTM or KMTE.CODMTE depending on KMTE.KTE
        /// For the other services: 10 * (MSE.CLM or MMU.CLM)
        /// </summary>
        public string SIZE_CLASS { get; set; }

        /// <summary>
        /// (PPR) - Electric Flag Type Category
        /// </summary>
        public string PPR_FCAT { get; set; }

        /// <summary>
        /// (RUO) - Water Flag Type Category
        /// </summary>
        public string RUTH { get; set; }

        /// <summary>
        /// (RUO) - Gas Flag Type Category
        /// </summary>
        public string RUTG { get; set; }
    }
}