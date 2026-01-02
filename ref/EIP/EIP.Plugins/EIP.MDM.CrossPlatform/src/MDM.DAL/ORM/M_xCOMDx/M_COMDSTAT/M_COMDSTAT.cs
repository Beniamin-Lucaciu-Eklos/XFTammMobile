using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{

    [ExcludeFromCodeCoverage]
    public class M_COMDSTAT
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Service Key
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Protocol number
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// Statistic type
        /// </summary>
        public MdmDailyDeviceCommunicationOutcome TYP { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public int VAL { get; set; }

        /// <summary>
        /// Last item update
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UPD { get; set; }
    }
}