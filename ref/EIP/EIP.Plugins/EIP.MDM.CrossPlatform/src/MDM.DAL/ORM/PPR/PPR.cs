using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.PPR
{
    [ExcludeFromCodeCoverage]
    public class PPRKEY : TrnModelKey
    {
        public const string Code = "PPRKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KPP { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KPP) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KPP = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KPP);
        }
    }

    [ExcludeFromCodeCoverage]
    public class PPR : PPRKEY, ITrnModel
    {
        /// <summary>
        /// Code
        /// </summary>
        public string CODRE { get; set; }
    }
}