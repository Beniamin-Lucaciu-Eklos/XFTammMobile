using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MMUEX
{
    [ExcludeFromCodeCoverage]
    public class M_MMUEX_MMU : M_MMUEX
    {
        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Hes Protocol code
        /// </summary>
        public string DL { get; set; }

        /// <summary>
        /// Date install (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMON { get; set; }

        /// <summary>
        /// Date removal (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMOF { get; set; }

        /// <summary>
        /// IP Address
        /// </summary>
        public string IPA { get; set; }

        /// <summary>
        /// IP Port
        /// </summary>
        public string IPP { get; set; }

        /// <summary>
        /// Telephone Number (primary)
        /// </summary>
        public string TEL { get; set; }

        /// <summary>
        /// Telephone Number (fax / other)
        /// </summary>
        public string TELD { get; set; }

        /// <summary>
        /// Communication mode
        /// </summary>
        public MdmCommunicationModeForElectricService? FCM { get; set; }

        /// <summary>
        /// Remote reading Id
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Physical address (ID multidrop GME)
        /// </summary>
        public int? INDFIS { get; set; }

        /// <summary>
        /// Service Key
        /// </summary>
        public MdmServiceKind KS { get; set; }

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

        /// <summary>
        /// Serial number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// CodUte
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// UTE key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Not Clock Synchronization flag (X = Clock synchronization not allowed, null otherwise)
        /// </summary>
        [StringBool()]
        public bool NCLK { get; set; }

        /// <summary>
        /// Meter status
        /// </summary>
        public MdmDeviceStatusKind FMS { get; set; }
    }
}
