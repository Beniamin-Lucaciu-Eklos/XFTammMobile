using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO
{
    [ExcludeFromCodeCoverage]
    public class SINFOCKEY : TrnModelKey
    {
        public const string Code = "SINFOCKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// ID Hierarchy
        /// </summary>
        public string IDH { get; set; }

        protected override string[] GetKeys()
        {
            return KeyToString(IDH).EnvelopInArray();
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDH);
        }
    }

    /// <summary>
    /// Company hierarchy
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class SINFOC : SINFOCKEY, ITrnModel
    {
        /// <summary>
        /// Hierarchy description
        /// </summary>
        [Column(DbType.String)]
        public string DHIE { get; set; }

        /// <summary>
        /// CompanyProfile Type: O=Owner, H=CompanyProfile, C=Company
        /// </summary>
        public MdmCompanyProfileKind TYCO { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class SINFOCEx : SINFOC
    {
        /// <summary>
        /// Number of companies
        /// </summary>
        public int NCOMP { get; set; }
    }
}