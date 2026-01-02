using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.FORN
{
    public class FORNKEY : TrnModelKey
    {
        public const string Code = "FORNKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KFO { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KFO) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KFO = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KFO);
        }
    }

    [ExcludeFromCodeCoverage]
    public class FORN : FORNKEY, ITrnModel
    {
        /// <summary>
        /// Description
        /// </summary>
        [Column(DbType.String)]
        public string RAG { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        [Column(DbType.String)]
        public string EMC { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class FORNEx : FORN, ITrnModel
    {
        /// <summary>
        /// Operational Unit Id list. Ech element of the list is calculated from W8UP as W8UP.(IDN+KUO)
        /// </summary>
        [Column(DbType.String)]
        public string OULST { get; set; }
    }
}
