using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.IMP
{
    [ExcludeFromCodeCoverage]
    public class IMPKEY : TrnModelKey
    {
        public const string Code = "IMPKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KIA { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KIA) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KIA = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KIA);
        }
    }

    [ExcludeFromCodeCoverage]
    public class IMP : IMPKEY, ITrnModel
    {
        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// plants - Name
        /// </summary>
        [Column(DbType.String)]
        public string DIA { get; set; }

        /// <summary>
        /// plants - Plant startup date (yyyyMM)
        /// </summary>
        [StringDate(StringDateMode.yyyyMM)]
        public DateTime AMINIA { get; set; }

        /// <summary>
        /// plants - Plant dismiss date (yyyyMM)
        /// </summary>
        [StringDate(StringDateMode.yyyyMM)]
        public DateTime AMENIA { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class IMPEx : IMP, ITrnModel
    {
        /// <summary>
        /// (SINFO) - Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }
    }
}
