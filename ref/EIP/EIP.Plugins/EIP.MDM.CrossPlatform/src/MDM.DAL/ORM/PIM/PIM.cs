using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.PIM
{
    [ExcludeFromCodeCoverage]
    public class PIMKEY : TrnModelKey
    {
        public const string Code = "PIMKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// ref Key IMP
        /// </summary>
        public string KIA { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KPP { get; set; }

        /// <summary>
        /// Plant startup date
        /// </summary>
        [StringDate(StringDateMode.yyyyMM)]
        public DateTime AMIN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KIA), KeyToString(KPP), KeyToString(AMIN, StringDateMode.yyyyMM) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KIA = ToStringKey(keys[1]);
            KPP = ToStringKey(keys[2]);
            AMIN = ToDateTimeKey(keys[3], StringDateMode.yyyyMM);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KIA) && IsKeyValid(KPP) && IsKeyValid(AMIN);
        }
    }

    [ExcludeFromCodeCoverage]
    public class PIM : PIMKEY, ITrnModel
    {
        /// <summary>
        /// plants - Plant dismiss date
        /// </summary>
        [StringDate(StringDateMode.yyyyMM)]
        public DateTime AMEN { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class PIMEx : PIM
    {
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
        /// (IMP) plants - Name
        /// </summary>
        [Column(DbType.String)]
        public string DIA { get; set; }
    }
}
