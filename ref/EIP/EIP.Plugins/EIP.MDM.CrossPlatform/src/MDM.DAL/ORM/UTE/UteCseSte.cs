using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTE
{
    [ExcludeFromCodeCoverage]
    public class UteCseSteKEY : TrnModelKey
    {
        public const string Code = "UteCseSteKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// ref UTE Key 
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// ref CSE Key 
        /// </summary>
        public string KCOM { get; set; }

        /// <summary>
        /// ref STE Key 
        /// </summary>
        public string KST { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUT), KeyToString(KCOM), KeyToString(KST) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUT = ToStringKey(keys[1]);
            KCOM = ToStringKey(keys[2]);
            KST = ToStringKey(keys[3]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUT) && IsKeyValid(KCOM) && IsKeyValid(KST);
        }
    }

    [ExcludeFromCodeCoverage]
    public class UteCseSte : UteCseSteKEY, ITrnModel
    {

    }
}
