using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.CLIE
{
    [ExcludeFromCodeCoverage]
    public class CLIEKEY : TrnModelKey
    {
        public const string Code = "CLIEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KCLIE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KCLIE) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KCLIE = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KCLIE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class CLIE : CLIEKEY, ITrnModel
    {
        /// <summary>
        /// Service list
        /// </summary>
        public string LKS { get; set; }

        /// <summary>
        /// code
        /// </summary>
        public string CODCLI { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(CODCLI), CODCLI);
        }
    }
}