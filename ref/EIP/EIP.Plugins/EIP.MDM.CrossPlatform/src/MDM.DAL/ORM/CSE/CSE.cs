using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.CSE
{
    [ExcludeFromCodeCoverage]
    public class CSEKEY : TrnModelKey
    {
        public const string Code = "CSEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KCOM { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KCOM) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KCOM = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KCOM);
        }
    }

    [ExcludeFromCodeCoverage]
    public class CSE : CSEKEY, ITrnModel
    {
        /// <summary>
        /// Description
        /// </summary>
        [Column(DbType.String)]
        public string DCOM { get; set; }

        /// <summary>
        /// Key Province
        /// </summary>
        public string KPRO { get; set; }

        /// <summary>
        /// Province Description 
        /// </summary>
        [Column(DbType.String)]
        public string DPRO { get; set; }

        /// <summary>
        /// Province Abbreviation
        /// </summary>
        [Column(DbType.String)]
        public string SPRO { get; set; }

        /// <summary>
        /// Key Region
        /// </summary>
        public string KREG { get; set; }

        /// <summary>
        /// Region Description 
        /// </summary>
        [Column(DbType.String)]
        public string DREG { get; set; }

        /// <summary>
        /// Region Description 
        /// </summary>
        [Column(DbType.String)]
        public string ZIP { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(DCOM), DCOM)
                .Add(nameof(DPRO), DPRO)
                .Add(nameof(DREG), DREG);
        }
    }

    [ExcludeFromCodeCoverage]
    public class CSEEx : CSE, ITrnModel
    {
        /// <summary>
        /// (SINFO) - Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }
    }
}