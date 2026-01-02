using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG
{
    [ExcludeFromCodeCoverage]
    public class M_PLGKEY : TrnModelKey
    {
        public const string Code = "M_PLGKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key PLG
        /// </summary>
        public string KPL { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KPL) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KPL = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KPL);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_PLG : M_PLGKEY, ITrnModel
    {
        /// <summary>
        /// Description
        /// </summary>
        public string DPL { get; set; }

        /// <summary>
        /// Primary flag
        /// </summary>
        [StringBool]
        public bool FPY { get; set; }

        /// <summary>
        /// Type (E=Enel2Beat hes, T=Terranova hes, A=Atlantica)
        /// </summary>
        public MdmHesPluginKind TYP { get; set; }

        /// <summary>
        /// Primary Url
        /// </summary>
        public string URL { get; set; }

        /// <summary>
        /// Secondary Url
        /// </summary>
        public string URL2 { get; set; }

        /// <summary>
        /// Security keys Web Service Url
        /// </summary>
        public string URLKWS { get; set; }

        /// <summary>
        /// Custom Parameters plugin-based (Json format) e.g. { "connectionFactory": "...", "securityImplementationKind" : "..." }
        /// </summary>
        public string CUSPARS { get; set; }

        /// <summary>
        /// Enabled features on primary URL (Enabled queues for Enel2Beat plugin)
        /// </summary>
        public string EFEAT { get; set; }

        /// <summary>
        /// Enabled features on secondary URL (Enabled queues for Enel2Beat plugin)
        /// </summary>
        public string EFEAT2 { get; set; }

        /// <summary>
        /// Client Certificate file content
        /// </summary>
        public byte[] CERCLI { get; set; }

        /// <summary>
        /// Client Certificate password
        /// </summary>
        public string PWDCLI { get; set; }

        /// <summary>
        /// Service Certificate file content
        /// </summary>
        public byte[] CERSER { get; set; }

        /// <summary>
        /// Service Certificate password
        /// </summary>
        public string PWDSER { get; set; }

        /// <summary>
        /// Enabled Hes Protocol codes separated by '|' character
        /// </summary>
        public string EPRT { get; set; }
    }
}