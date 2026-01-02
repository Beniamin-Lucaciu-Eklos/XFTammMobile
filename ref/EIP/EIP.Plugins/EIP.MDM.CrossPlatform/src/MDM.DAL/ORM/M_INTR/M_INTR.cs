using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_INTR
{
    [ExcludeFromCodeCoverage]
    public class M_INTRKEY : TrnModelKey
    {
        public const string Code = nameof(M_INTRKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Start date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTS { get; set; }

        /// <summary>
        /// Key table SINFO
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key table UTE
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Key table MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Phase: 1=L1(or R), 2=L2 (or S), 3 =L3 (or T)
        /// </summary>
        public MdmElectricPowerPhase PHS { get; set; }

        /// <summary>
        /// Type: V=Voltage interruption, P = Power failure
        /// </summary>
        public MdmElectricInterruptionKind TYP { get; set; }

        /// <summary>
        /// Duration (secs)
        /// </summary>
        public long DUR { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(DTS,  StringDateMode.yyyyMMddHHmmss), KeyToString(IDN), KeyToString(KUT), KeyToString(KSE), KeyEnumToString(PHS), KeyEnumToString(TYP), KeyToString(DUR)
            };
        }

        public override void MapKeys(string[] keys)
        {
            DTS = ToDateTimeKey(keys[0], StringDateMode.yyyyMMddHHmmss);
            IDN = ToStringKey(keys[1]);
            KUT = ToStringKey(keys[2]);
            KSE = ToStringKey(keys[3]);
            PHS = ToEnumKey<MdmElectricPowerPhase>(keys[4]).Value;
            TYP = ToEnumKey<MdmElectricInterruptionKind>(keys[5]).Value;
            DUR = ToLongKey(keys[6]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(DTS) && IsKeyValid(IDN) && IsKeyValid(KUT) && IsKeyValid(KSE) && IsKeyValid(PHS) && IsKeyValid(TYP) && IsKeyValid(DUR);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_INTR : M_INTRKEY, ITrnModel
    {
        /// <summary>
        /// Statistics (additional content data serialized JSON)
        /// </summary>
        [Column(DbType.String)]
        public string DAT { get; set; }

        /// <summary>
        /// HES Acquisition (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTA { get; set; }

        /// <summary>
        /// Receveing date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Key M_SCMD (for interruptions acquired from stand alone command)
        /// </summary>
        public string KSCMD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_INTREx : M_INTR
    {
        /// <summary>
        /// Company name
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// Meter serial number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// Supply poiint code
        /// </summary>
        public string CODUTE { get; set; }
    }
}
