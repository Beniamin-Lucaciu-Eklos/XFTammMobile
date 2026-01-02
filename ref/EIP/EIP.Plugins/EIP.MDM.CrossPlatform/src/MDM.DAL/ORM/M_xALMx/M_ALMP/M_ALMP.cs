using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    [ExcludeFromCodeCoverage]
    public class M_ALMPKEY : TrnModelKey
    {
        public const string Code = nameof(M_ALMPKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Alarm value
        /// </summary>
        public int VAL { get; set; }

        /// <summary>
        /// Alarm Type
        /// </summary>
        public MdmAlarmType TYP { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(KSE), KeyToString(VAL), KeyEnumToString(TYP), KeyToString(IDN) };
        }

        public override void MapKeys(string[] keys)
        {
            KSE = ToStringKey(keys[0]);
            VAL = ToIntKey(keys[1]);
            TYP = ToEnumKey<MdmAlarmType>(keys[2]).Value;
            IDN = ToStringKey(keys[3]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(KSE) && IsKeyValid(VAL) && IsKeyValid(TYP) && IsKeyValid(IDN);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_ALMP : M_ALMPKEY
    {
        /// <summary>
        /// Key M_ALM
        /// </summary>
        public long? KALM { get; set; }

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
        /// Start Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTS { get; set; }

        /// <summary>
        /// Manual resolution, when applicable
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTM { get; set; }

        /// <summary>
        /// Alarm counter, with increment depending on specific alarm
        /// </summary>
        public int ALMN { get; set; }

        /// <summary>
        /// Reference date of ALMN
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTN { get; set; }

        /// <summary>
        /// Counter to autosolve the alarm, with increment depending on specific alarm
        /// </summary>
        public int SLVN { get; set; }

        /// <summary>
        /// Configuration in use
        /// </summary>
        public string ACFG { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Update date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UPD { get; set; }

        /// <summary>
        /// Marking timestamp (format yyMMddHHmmssfff)
        /// </summary>
        public long? PTAG { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ALMP_Timing : M_ALMPKEY
    {
        /// <summary>
        /// Key M_ALM
        /// </summary>
        public long? KALM { get; set; }

        /// <summary>
        /// Manual resolution, when applicable
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTM { get; set; }

        /// <summary>
        /// Occurrence date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTO { get; set; }

        /// <summary>
        /// Alarm counter, with increment depending on specific alarm
        /// </summary>
        public int ALMN { get; set; }

        /// <summary>
        /// Reference date of ALMN
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTN { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ALMP_DEVDATAID : M_ALMP
    {
        public long DEVDATAID {get; set; }
    }
}
