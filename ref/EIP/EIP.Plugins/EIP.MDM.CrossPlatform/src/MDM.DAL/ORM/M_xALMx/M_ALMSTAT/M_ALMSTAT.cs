using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{

    [ExcludeFromCodeCoverage]
    public class M_ALMSTAT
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
        /// Source
        /// </summary>
        public MdmAlarmSource SRC { get; set; }

        /// <summary>
        /// Alarm Category
        /// </summary>
        public MdmAlarmCategory CAT { get; set; }

        /// <summary>
        /// Alarm Severity
        /// </summary>
        public MdmAlarmSeverity SEV { get; set; }

        /// <summary>
        /// Protocol number
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// PhysicalDeliveryPointsCategory, can be MdmOrmElectricPhysicalDeliveryPointsCategory or MdmOrmgasPhysicalDeliveryPointsCategory or MdmOrmWaterPhysicalDeliveryPointsCategory 
        /// </summary>
        public string FCAT { get; set; }

        /// <summary>
        /// Statistic type
        /// </summary>
        public MdmStatisticType TYP { get; set; }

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