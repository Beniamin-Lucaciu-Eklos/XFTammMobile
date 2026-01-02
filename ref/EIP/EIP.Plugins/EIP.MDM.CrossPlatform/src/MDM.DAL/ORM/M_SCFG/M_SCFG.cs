using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG
{
    [ExcludeFromCodeCoverage]
    public class M_SCFGKEY : TrnModelKey
    {
        public const string Code = "M_SCFGKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Param Name
        /// </summary>
        public string PARAM { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(PARAM) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            PARAM = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(PARAM);
        }
    }

    /// <summary>
    /// Company Configurations (Parameters, Modules enabled, etc.)
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_SCFG : M_SCFGKEY, ITrnModel
    {
        /// <summary>
        /// Param Value
        /// </summary>
        [Column(DbType.String)]
        public string VALPARAM { get; set; }

        public M_SCFG()
        {
        }

        public M_SCFG(string idn, string param, string valParam)
        {
            IDN = idn;
            PARAM = param;
            VALPARAM = valParam;
        }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(VALPARAM), VALPARAM);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_SCFGEx : M_SCFG
    {
        /// <summary>
        /// Company description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }
    }
}