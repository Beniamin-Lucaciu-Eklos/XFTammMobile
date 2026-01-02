using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.STE
{
    [ExcludeFromCodeCoverage]
    public class STEKEY : TrnModelKey
    {
        public const string Code = "STEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KST { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KST) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KST = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KST);
        }
    }

    [ExcludeFromCodeCoverage]
    public class STE : STEKEY, ITrnModel
    {
        /// <summary>
        /// Code
        /// </summary>
        public string CODSTE { get; set; }

        /// <summary>
        /// Toponym
        /// </summary>
        [Column(DbType.String)]
        public string HST { get; set; }

        /// <summary>
        /// Name
        /// </summary>
        [Column(DbType.String)]
        public string SST { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [Column(DbType.String)]
        public string DST { get; set; }

        /// <summary>
        /// Fraction / Area / Neighborhood
        /// </summary>
        [Column(DbType.String)]
        public string LOC { get; set; }

        /// <summary>
        /// ref Key CSE
        /// </summary>
        public string KCOM { get; set; }

        /// <summary>
        /// ZIP (if different from CSE)
        /// </summary>
        [Column(DbType.String)]
        public string ZIP { get; set; }

        /// <summary>
        /// Zone for sorting - visualization
        /// </summary>
        public string ZON { get; set; }

        /// <summary>
        /// ???
        /// </summary>
        public string KPN { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(DST), DST);
        }
    }

    [ExcludeFromCodeCoverage]
    public class STEEx : STE, ITrnModel
    {
        /// <summary>
        /// (SINFO) - Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

    }
}