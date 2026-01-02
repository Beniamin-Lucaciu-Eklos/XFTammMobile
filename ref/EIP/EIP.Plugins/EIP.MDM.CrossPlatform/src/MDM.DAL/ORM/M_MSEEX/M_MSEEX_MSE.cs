using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX
{
    [ExcludeFromCodeCoverage]
    public class M_MSEEX_MSE : M_MSEEX
    {
        /// <summary>
        /// Hes Protocol code
        /// </summary>
        public string PRT_VCHECK { get; set; }

        /// <summary>
        /// Remote reading Id
        /// </summary>
        public string IDTLT { get; set; }

    }
    public class M_MSEEX_MMU : M_MSEEX_MSE
    {

        /// <summary>
        /// Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Key MMU
        /// </summary>
        public string KMU { get; set; }

        /// <summary>
        /// Date install (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DMON { get; set; }

        /// <summary>
        /// Date removal (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DMOF { get; set; }

        /// <summary>
        /// Serial number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// CodUte
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Meter status: A=Available/Disponibile, I=Installed/Installato, V=Verify/Verifica, N=Removed/Dismesso
        /// </summary>
        public MdmDeviceStatusKind FMS { get; set; }

        /// <summary>
        /// Company ID from the MSE table
        /// </summary>
        public string MSEIDN { get; set; }

        /// <summary>
        /// Communication mode
        /// </summary>
        public MdmCommunicationModeForElectricService? FCM { get; set; }
    }
}
