using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    [ExcludeFromCodeCoverage]
    public class M_ALMOKEY : TrnModelKey
    {
        public const string Code = nameof(M_ALMOKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Alarm ID
        /// </summary>
        public long ID { get; set; }

        [IdentityColumn]
        /// <summary>
        /// Key
        /// </summary>
        public long KID { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(ID), KeyToString(KID) };
        }

        public override void MapKeys(string[] keys)
        {
            ID = ToLongKey(keys[0]);
            KID = ToLongKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(ID) && IsKeyValid(KID);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_ALMO : M_ALMOKEY
    {
        /// <summary>
        /// Occurrence date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTO { get; set; }

        /// <summary>
        /// Detection date 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTD { get; set; }

        /// <summary>
        /// Further info  (Json format, depends on alarm and service)
        /// </summary>
        public string FINFO { get; set; }
    }
}