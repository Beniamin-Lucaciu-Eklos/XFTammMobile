using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XPERMISSIONS
{
    [ExcludeFromCodeCoverage]
    public class XPERMISSIONSKEY : TrnModelKey
    {
        public const string Code = "XPERMISSIONSKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Type: S = Special, E = Data editing, C = Content, X = External software, M = Menu, T = Tree, (H = Hidden)
        /// </summary>
        public TrnSwFeatureKind TYP { get; set; }

        /// <summary>
        /// ID Function: first character equal to TYP
        /// </summary>
        public string IDPER { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyEnumToString(TYP), KeyToString(IDPER) };
        }

        public override void MapKeys(string[] keys)
        {
            TYP = ToEnumKey<TrnSwFeatureKind>(keys[0]).Value;
            IDPER = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(TYP) && IsKeyValid(IDPER);
        }

    }

    /// <summary>
    /// Dictionary of functions
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class XPERMISSIONS : XPERMISSIONSKEY, ITrnModel
    {
        /// <summary>
        /// Application Name
        /// </summary>
        public TrnApplicationKind APPN { get; set; }

        /// <summary>
        /// Function encoding: (RETI4 = DAC_[function code])
        /// </summary>
        public string DAC { get; set; }

        /// <summary>
        /// Function description
        /// </summary>
        public string DES { get; set; }

        /// <summary>
        /// NULL if valid for all Services, otherwise list of Services separated by $ character: 
        /// G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public string LKS { get; set; }

        /// <summary>
        /// NULL if always active, otherwise list of Modules separated by '|' character (i.e. positions 1, 6, 11, 15)
        /// </summary>
        public string LMO { get; set; }

        /// <summary>
        /// Display Order
        /// </summary>
        public int? ORD { get; set; }

        public static XPERMISSIONS CreateWebTrnPermission(TrnLanguage language)
        {
            return new XPERMISSIONS
            {
                IDPER = MdmConstants.TrnPermissionCode,
                TYP = TrnSwFeatureKind.Hidden,
                APPN = TrnApplicationKind.Web,
                DAC = "MDM_TRN",
                DES = language == TrnLanguage.IT ? "Autorizzazione speciale Terranova" : "Terranova special permission"
            };
        }
    }

    [ExcludeFromCodeCoverage]
    public class XPERMISSIONSEx : XPERMISSIONS
    {
        /// <summary>
        /// Flag enabled: A = Enabled, N = Disabled
        /// </summary>
        public MdmSwFeatureActivationStatus FAB { get; set; }
    }
}