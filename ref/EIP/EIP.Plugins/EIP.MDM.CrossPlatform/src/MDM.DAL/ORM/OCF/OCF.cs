using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.OCF
{
    [ExcludeFromCodeCoverage]
    public class OCFKEY : TrnModelKey
    {
        public const string Code = "OCFKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Profile key (OPC.KOC)
        /// </summary>
        public string KOC { get; set; }

        /// <summary>
        /// Function code: equal to concatenation XPERMISSIONS.TYP + XPERMISSIONS.IDPER
        /// </summary>
        public string FFU { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KOC), KeyToString(FFU) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KOC = ToStringKey(keys[1]);
            FFU = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KOC) && IsKeyValid(FFU);
        }
    }

    /// <summary>
    /// Functions enabled on Profile
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class OCF : OCFKEY, ITrnModel
    {
        /// <summary>
        /// Flag enabled: A = Enabled, N = Disabled
        /// </summary>
        public MdmSwFeatureActivationStatus FAB { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(FAB), FAB);
        }
    }

    [ExcludeFromCodeCoverage]
    public class OCFEX : OCF
    {
        /// <summary>
        /// XPERMISSIONS.DES
        /// </summary>
        public string DES { get; set; }
    }

    public static class OCFHelper
    {
        public static string BuildFFU(string xperTyp, string xperIdper)
        {
            return string.Concat(xperTyp, xperIdper);
        }
    }
}