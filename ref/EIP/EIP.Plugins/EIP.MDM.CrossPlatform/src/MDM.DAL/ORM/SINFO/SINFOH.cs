using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO
{
    [ExcludeFromCodeCoverage]
    public class SINFOHKEY : TrnModelKey
    {
        public const string Code = "SINFOHKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// ID Hierarchy (SINFOC.IDH)
        /// </summary>
        public string IDH { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(IDH) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            IDH = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(IDH);
        }
    }

    /// <summary>
    /// Company hierarchy mapping
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class SINFOH : SINFOHKEY, ITrnModel
    {
    }
}