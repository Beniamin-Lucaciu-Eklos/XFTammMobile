using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGNOPE
{
    [ExcludeFromCodeCoverage]
    public class LGNOPEKEY : TrnModelKey
    {
        public const string Code = "LGNOPEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company hierarchy ID (Key table SINFOH)
        /// </summary>
        public string IDH { get; set; }

        /// <summary>
        /// Key LGN
        /// </summary>
        public string KLGN { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDH), KeyToString(KLGN), KeyToString(IDN) };
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
            KLGN = ToStringKey(keys[1]);
            IDN = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDH) && IsKeyValid(KLGN) && IsKeyValid(IDN);
        }
    }

    /// <summary>
    /// Mapping LGN - OPE
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class LGNOPE : LGNOPEKEY, ITrnModel
    {
        /// <summary>
        /// Key OPE
        /// </summary>
        public string KOP { get; set; }
    }
}