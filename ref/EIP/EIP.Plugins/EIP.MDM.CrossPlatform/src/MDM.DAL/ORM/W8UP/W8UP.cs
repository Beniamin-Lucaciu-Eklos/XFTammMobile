using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.W8UP
{
    public class W8UPKEY : TrnModelKey
    {
        public const string Code = "W8UPKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// W8UO Key
        /// </summary>
        public string KUO { get; set; }

        /// <summary>
        /// FORN key (FORN.FFO = 'O')
        /// </summary>
        public string KOP { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUO), KeyToString(KOP) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUO = ToStringKey(keys[1]);
            KOP = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUO) && IsKeyValid(KOP);
        }
    }

    [ExcludeFromCodeCoverage]
    public class W8UP : W8UPKEY, ITrnModel
    {
    }
}
