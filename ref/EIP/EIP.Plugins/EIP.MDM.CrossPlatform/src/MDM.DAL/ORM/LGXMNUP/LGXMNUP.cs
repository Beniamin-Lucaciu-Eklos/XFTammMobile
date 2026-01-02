using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGXMNUP
{
    [ExcludeFromCodeCoverage]
    public class LGXMNUPKEY : TrnModelKey
    {
        public const string Code = "LGXMNUPKEY";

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
        /// Application Name
        /// </summary>
        public TrnApplicationKind APPN { get; set; }

        /// <summary>
        /// Key Menu
        /// </summary>
        public string KMN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDH), KeyToString(KLGN), KeyEnumToString(APPN), KeyToString(KMN) };
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
            KLGN = ToStringKey(keys[1]);
            APPN = ToEnumKey<TrnApplicationKind>(keys[2]).Value;
            KMN = ToStringKey(keys[3]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDH) && IsKeyValid(KLGN) && IsKeyValid(APPN) && IsKeyValid(KMN);
        }
    }

    [ExcludeFromCodeCoverage]
    public class LGXMNUP : LGXMNUPKEY, ITrnModel
    {
    }
}