using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE
{
    [ExcludeFromCodeCoverage]
    public class M_PLGMSEKEY : TrnModelKey
    {
        public const string Code = "M_PLGMSEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KSE) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KSE = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KSE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_PLGMSE : M_PLGMSEKEY, ITrnModel
    {

        /// <summary>
        /// Key PLG
        /// </summary>
        public string KPL { get; set; }
    }
}