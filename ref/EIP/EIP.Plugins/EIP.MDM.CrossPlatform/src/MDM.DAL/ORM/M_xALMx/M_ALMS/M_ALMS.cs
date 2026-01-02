using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    [ExcludeFromCodeCoverage]
    public class M_ALMSKEY : TrnModelKey
    {
        public const string Code = nameof(M_ALMSKEY);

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
    public class M_ALMS : M_ALMSKEY
    {
        /// <summary>
        /// Timestamp (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTS { get; set; }

        /// <summary>
        /// Resolution Status
        /// </summary>
        public MdmAlarmStatus FST { get; set; }

        /// <summary>
        /// Note
        /// </summary>
        [StringTruncate(255)]
        public string NTE { get; set; }

        /// <summary>
        /// Last Editing Operator
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }
    }
}