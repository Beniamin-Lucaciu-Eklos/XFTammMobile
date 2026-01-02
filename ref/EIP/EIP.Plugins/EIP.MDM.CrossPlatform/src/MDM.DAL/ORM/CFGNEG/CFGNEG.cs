using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG
{
    /// <summary>
    /// Company Configurations (Parameters, Modules enabled, etc.)
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class CFGNEG : M_SCFGKEY, ITrnModel
    {
        /// <summary>
        /// Param Value
        /// </summary>
        [Column(DbType.String)]
        public string VALPARAM { get; set; }

        public CFGNEG()
        {
        }

        public CFGNEG(string idn, string param, string valParam)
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
    public class CFGNEGEx : CFGNEG
    {
        /// <summary>
        /// Company description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }
    }
}