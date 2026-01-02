using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG
{
    [ExcludeFromCodeCoverage]
    public class M_TRIGSOURCEKEY : TrnModelKey
    {
        public const string Code = nameof(M_TRIGSOURCEKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key, depending on TYPT: device installation/removal => KMU, change of calling window => KSE, change of valve state => KSE, change of orphan state => KSE
        /// </summary>
        public string KSRC { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KSRC) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KSRC = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KSRC);
        }
    }
}