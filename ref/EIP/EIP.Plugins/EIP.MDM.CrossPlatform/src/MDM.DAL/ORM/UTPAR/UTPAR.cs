using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTPAR
{
    [ExcludeFromCodeCoverage]
    public static class UTPARConstants
    {
        public const string PrepaymentThresholds = "PPTH";
        public const string PrepaymentMode = "PPMD";
    }

    [ExcludeFromCodeCoverage]
    public class UTPARKEY : TrnModelKey
    {
        public const string Code = "UTPARKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// User ID
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Parameter
        /// </summary>
        public string PAR { get; set; }

        /// <summary>
        /// Starting Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTIN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUT), KeyToString(PAR), KeyToString(DTIN, StringDateMode.yyyyMMdd) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUT = ToStringKey(keys[1]);
            PAR = ToStringKey(keys[2]);
            DTIN = ToDateTimeKey(keys[3], StringDateMode.yyyyMMdd);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUT) && IsKeyValid(PAR) && IsKeyValid(DTIN);
        }
    }

    /// <summary>
    /// Company
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class UTPAR : UTPARKEY, ITrnModel
    {
        /// <summary>
        /// Ending Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTEN { get; set; }

        /// <summary>
        /// Parameter String Value
        /// </summary>
        public string VAS { get; set; }

        /// <summary>
        /// Parameter Numeric Value
        /// </summary>
        public double? VAN { get; set; }

        /// <summary>
        /// Last Update User
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Last Update timestamp
        /// </summary>        
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime UPD { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(DTEN), DTEN)
                .Add(nameof(VAS), VAS);
        }
    }

    [ExcludeFromCodeCoverage]
    public class UTPARPrepaidSupplyPoint : UTPAR
    {
        public MdmServiceKind KS { get; set; }
        public string KSE { get; set; }
        public string CODMSE { get; set; }
        public string CODUTE { get; set; }
        public MdmReachabilityKind Reachability { get; set; }
    }
}