using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    [ExcludeFromCodeCoverage]
    public class M_XLYCOMDKEY : TrnModelKey
    {
        public const string Code = nameof(M_XLYCOMDKEY);

        protected override string GetCode()
        { return Code; }

        /// <summary>
        /// DTLY (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTLY { get; set; }

        /// <summary>
        /// Key table SINFO
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key table MSE
        /// </summary>
        public string KSE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(DTLY,  StringDateMode.yyyyMMdd), KeyToString(IDN), KeyToString(KSE)
            };
        }

        public override void MapKeys(string[] keys)
        {
            DTLY = ToDateTimeKey(keys[0], StringDateMode.yyyyMMdd);
            IDN = ToStringKey(keys[1]);
            KSE = ToStringKey(keys[3]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(DTLY) && IsKeyValid(IDN) && IsKeyValid(KSE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_XLYCOMD : M_XLYCOMDKEY, ITrnModel
    {
        /// <summary>
        /// Expected device communications
        /// </summary>
        public int NEXP { get; set; }

        /// <summary>
        /// Informations used to calculate expected communications
        /// </summary>
        public string DAT { get; set; }

        /// <summary>
        /// Date last edit
        /// </summary>
        public long UPD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_XLYCOMD_OverPeriod : M_XLYCOMDKEY, ITrnModel
    {
        /// <summary>
        /// Number of days over which the data is considered
        /// </summary>
        public int NDAYS { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_XLYCOMD_MissingCommInfo : M_XLYCOMDKEY, ITrnModel
    {
        /// <summary>
        /// Total missing expected device communications over the considered days
        /// </summary>
        public int MISSINGCOMMS { get; set; }

        /// <summary>
        /// Alarm counter if it exists
        /// </summary>
        public int ALMN { get; set; }

        /// <summary>
        /// Number of days after the processing alarm, if it exists, with OK communications
        /// </summary>
        public int COMMAFTERALARM { get; set; }
    }

}