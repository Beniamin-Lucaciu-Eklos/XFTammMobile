using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCFG
{
    [ExcludeFromCodeCoverage]
    public class M_MDMCFGKEY : TrnModelKey
    {
        public const string Code = nameof(M_MDMCFGKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Parameter
        /// </summary>
        public string PARAM { get; set; }

        /// <summary>
        /// ID Server on apply value parameter
        /// </summary>
        public string CORE { get; set; }

        /// <summary>
        /// Start validity (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTIN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(PARAM), KeyToString(CORE), KeyToString(DTIN, StringDateMode.yyyyMMddHHmmss) };
        }

        public override void MapKeys(string[] keys)
        {
            PARAM = ToStringKey(keys[0]);
            CORE = ToStringKey(keys[1]);

            DTIN = ToDateTimeKey(keys[2], StringDateMode.yyyyMMddHHmmss); ;

        }

        public override bool IsValid()
        {
            return IsKeyValid(PARAM) && IsKeyValid(CORE) && IsKeyValid(DTIN);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_MDMCFG : M_MDMCFGKEY, ITrnModel
    {
        /// <summary>
        /// Value Parameter
        /// </summary>
        [Column(DbType.String)]
        public string VALPARAM { get; set; }       

        /// <summary>
        /// End validity (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTEN { get; set; }
    }
}