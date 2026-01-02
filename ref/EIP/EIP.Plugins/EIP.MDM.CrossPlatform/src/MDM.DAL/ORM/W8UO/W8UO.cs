using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO
{
    public class W8UOKEY : TrnModelKey
    {
        public const string Code = "W8UOKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KUO { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUO) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUO = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUO);
        }
    }

    [ExcludeFromCodeCoverage]
    public class W8UO : W8UOKEY, ITrnModel
    {
        /// <summary>
        /// Description
        /// </summary>
        [Column(DbType.String)]
        public string RAG { get; set; }

        /// <summary>
        /// FORN key in case of external provider
        /// </summary>
        [Column(DbType.String)]
        public string KFO { get; set; }
    }
}
