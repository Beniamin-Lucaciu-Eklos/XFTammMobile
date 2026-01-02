using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XMNU
{
    [ExcludeFromCodeCoverage]
    public class XMNUKEY : TrnModelKey
    {
        public const string Code = "XMNUKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Application name: 'D' = Desktop (Default), 'W' = Web, 'M' = Mobile
        /// </summary>
        public TrnApplicationKind APPN { get; set; }

        /// <summary>
        /// Key menu
        /// </summary>
        public string KMN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyEnumToString(APPN), KeyToString(KMN) };
        }

        public override void MapKeys(string[] keys)
        {
            APPN = ToEnumKey<TrnApplicationKind>(keys[0]).Value;
            KMN = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(APPN) && IsKeyValid(KMN);
        }
    }

    /// <summary>
    /// Web Menu and Components
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class XMNU : XMNUKEY, ITrnModel
    {
        /// <summary>
        /// Key parent menu (NULL if root)
        /// </summary>
        public string KMNP { get; set; }

        /// <summary>
        /// Url
        /// </summary>
        public string URL { get; set; }

        /// <summary>
        /// Component to display (chiave parlante della risorsa da usare)
        /// </summary>
        public string DES { get; set; }

        /// <summary>
        /// Display order
        /// </summary>
        public int ORD { get; set; }

        /// <summary>
        /// General component, i.e. displayed when no environment is selected
        /// </summary>
        [StringBool()]
        public bool GEN { get; set; }

        /// <summary>
        /// List of services enabled for Smart Metering, separated by $ character: G = Gas, E = Electricity, H = Water, T = Heating
        /// </summary>
        public string LKSSM { get; set; }

        /// <summary>
        /// List of services enabled for Smart Grid, separated by $ character:  G = Gas, H = Water, A = All
        /// </summary>
        public string LKSSG { get; set; }

        /// <summary>
        /// List of services enabled for Smart City, separated by $ character: R = Noise, M = PM10 , U = Radiations, V = Environment
        /// </summary>
        public string LKSST { get; set; }

        /// <summary>
        /// List of services enabled for Smart Lighting, separated by $ character: E = Electricity
        /// </summary>
        public string LKSSL { get; set; }

        /// <summary>
        /// List of services enabled for Smart Network, separated by $ character: Z = MHz_169 , Y = Power Line , X = Point To Point
        /// </summary>
        public string LKSSN { get; set; }

        /// <summary>
        /// List of required modules (sepator "|")
        /// </summary>
        public string LMO { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class XMNUEx : XMNU
    {
        /// <summary>
        /// Selected by user as a Favourite
        /// </summary>
        [StringBool()]
        public bool FAV { get; set; }
        /// <summary>
        /// Menu item status: Enabled or Disabled
        /// </summary>
        public MdmSwFeatureActivationStatus FAB { get; set; }

        public XMNUEx() { }

        public XMNUEx(XMNU xmnu, MdmSwFeatureActivationStatus fab, bool fav)
        {
            APPN = xmnu.APPN;
            KMN = xmnu.KMN;
            KMNP = xmnu.KMNP;
            URL = xmnu.URL;
            DES = xmnu.DES;
            ORD = xmnu.ORD;
            GEN = xmnu.GEN;
            LKSSM = xmnu.LKSSM;
            LKSSG = xmnu.LKSSG;
            LKSST = xmnu.LKSST;
            LKSSL = xmnu.LKSSL;
            LKSSN = xmnu.LKSSN;
            LMO = xmnu.LMO;
            FAB = fab;
            FAV = fav;
        }
    }
}