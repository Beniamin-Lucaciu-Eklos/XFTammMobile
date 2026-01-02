using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTV
{
    [ExcludeFromCodeCoverage]
    public class UTVKEY : TrnModelKey
    {
        public const string Code = "UTVKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KUV { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUV) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUV = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUV);
        }
    }

    [ExcludeFromCodeCoverage]
    public class UTV : UTVKEY, ITrnModel
    {
        /// <summary>
        /// ref key UTC
        /// </summary>
        public string KUC { get; set; }

        /// <summary>
        /// ref key UTE
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Start month
        /// </summary>
        [StringDate(StringDateMode.yyyyMM)]
        public DateTime AMIN { get; set; }

        /// <summary>
        /// End month
        /// </summary>
        [StringDate(StringDateMode.yyyyMM)]
        public DateTime AMEN { get; set; }

        /// <summary>
        /// Start Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DVON { get; set; }

        /// <summary>
        /// End Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DVOF { get; set; }

        /// <summary>
        /// Electricity: Tension type
        /// </summary>
        public MdmPhysicalQuantityRangeKind? TTE { get; set; }

        /// <summary>
        /// Operator last edit
        /// </summary>
        public string UPV { get; set; }

        /// <summary>
        /// Date last edit
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? DTV { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class UTVEx : UTV
    {
        /// <summary>
        /// (UTE) - User - Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (UTE) - User - Service Key
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Funct(UTV.TTe o UTE.XMB) -> Tension (UTV.TTE) for Electric service or Pressure (UTE.XMB) for Gas service
        /// </summary>
        public MdmPhysicalQuantityRangeKind? TENS_PRES { get; set; }
    }
}
