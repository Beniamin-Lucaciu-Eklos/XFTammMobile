using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualService.HealthItemVirtualService;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMVSM
{
    [ExcludeFromCodeCoverage]
    public class M_MDMVSMKEY : TrnModelKey
    {
        public const string Code = nameof(M_MDMVSMKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Parameter
        /// </summary>
        public string SERV { get; set; }

        /// <summary>
        /// ID Server on apply value parameter
        /// </summary>
        public string TASK { get; set; }

        /// <summary>
        /// Core
        /// </summary>
        public string CORE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(SERV), KeyToString(TASK), KeyToString(CORE) };
        }

        public override void MapKeys(string[] keys)
        {
            SERV = ToStringKey(keys[0]);
            TASK = ToStringKey(keys[1]);
            CORE = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(SERV) && IsKeyValid(TASK) && IsKeyValid(CORE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_MDMVSM : M_MDMVSMKEY, ITrnModel
    {
        /// <summary>
        /// ActivityID
        /// </summary>
        public string ACTID { get; set; }

        /// <summary>
        /// Message
        /// </summary>
        [StringTruncate(100)]
        public string MSG { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public HealthItemStatus FST { get; set; }
        /// <summary>
        /// Last Update data (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTL { get; set; }

        /// <summary>
        /// Value Parameter
        /// </summary>
        [Column(DbType.String)]
        public string VALPARAM { get; set; }

        /// <summary>
        /// Last item update
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UPD { get; set; }
    }
}