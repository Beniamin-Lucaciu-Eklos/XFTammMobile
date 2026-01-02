using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGNPREF
{
    [ExcludeFromCodeCoverage]
    public class LGNPREFKEY : TrnModelKey
    {
        public const string Code = "LGNPREFKEY";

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
        /// Type
        /// </summary>
        public string TPREF { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDH), KeyToString(KLGN), KeyToString(TPREF) };
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
            KLGN = ToStringKey(keys[1]);
            TPREF = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDH) && IsKeyValid(KLGN) && IsKeyValid(TPREF);
        }
    }

    /// <summary>
    /// Operator preferneces
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class LGNPREF : LGNPREFKEY, ITrnModel
    {
        /// <summary>
        /// Type
        /// </summary>
        public string VPREF { get; set; }
    }
}