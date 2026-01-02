using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.OPC
{
    [ExcludeFromCodeCoverage]
    public class OPCKEY : TrnModelKey
    {
        public const string Code = "OPCKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Profile key: starting with '#' means pre-defined
        /// </summary>
        public string KOC { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KOC) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KOC = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KOC);
        }
    }

    /// <summary>
    /// Profiles
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class OPC : OPCKEY, ITrnModel
    {
        /// <summary>
        /// Application Kind
        /// </summary>
        public TrnApplicationKind APPN { get; set; }

        /// <summary>
        /// Profile type: 'A' Administrator, 'O' Operator
        /// </summary>
        public MdmSwProfileKind? TYPP { get; set; }

        /// <summary>
        /// Profile name
        /// </summary>
        [Column(DbType.String)]
        public string DOC { get; set; }

        /// <summary>
        /// Profile description
        /// </summary>
        [Column(DbType.String)]
        public string DOCEX { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(DOC), DOC)
                .AddIf(() => nameof(TYPP), TYPP);
        }
    }

    [ExcludeFromCodeCoverage]
    public class OPCEx : OPC
    {
        /// <summary>
        /// Company Name
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(DNE1), DNE1);
        }
    }
}