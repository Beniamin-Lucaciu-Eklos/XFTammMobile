using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGCTLP
{
    [ExcludeFromCodeCoverage]
    public class LGCTLPKEY : TrnModelKey
    {
        public const string Code = "LGCTLPKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Hiercarchy ID
        /// </summary>
        public string IDH { get; set; }

        /// <summary>
        /// Key Table LGN
        /// </summary>
        public string KLGN { get; set; }

        /// <summary>
        /// Id Control (can be a grid, a form, other)
        /// </summary>
        public string IDCTL { get; set; }

        /// <summary>
        /// Id Element (e.g. column in case of grids)
        /// </summary>
        public string IDEL { get; set; }

        /// <summary>
        /// Preset Type (W = Width, P = Position, V = Visibility, L = Length, etc.)
        /// </summary>
        public string TYPP { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDH), KeyToString(KLGN), KeyToString(IDCTL), KeyToString(IDEL), KeyToString(TYPP) };
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
            KLGN = ToStringKey(keys[1]);
            IDCTL = ToStringKey(keys[2]);
            IDEL = ToStringKey(keys[3]);
            TYPP = ToStringKey(keys[4]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDH) && IsKeyValid(KLGN) && IsKeyValid(IDCTL) && IsKeyValid(IDEL) && IsKeyValid(TYPP);
        }
    }

    /// <summary>
    /// Control Preferences
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class LGCTLP : LGCTLPKEY, ITrnModel
    {
        /// <summary>
        /// Preset Value
        /// </summary>
        [Column(DbType.String)]
        public string VALP { get; set; }
    }
}