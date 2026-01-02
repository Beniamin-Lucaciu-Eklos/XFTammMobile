using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGNACL
{
    [ExcludeFromCodeCoverage]
    public class LGNACLKEY : TrnModelKey
    {
        public const string Code = "LGNACLKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Username
        /// </summary>
        public string USN { get; set; }

        /// <summary>
        /// Date of login
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTIN { get; set; }

        /// <summary>
        /// IP Address
        /// </summary>
        public string IPADDR { get; set; }

        /// <summary>
        /// Login Result
        /// </summary>
        public TrnLoginResult FST { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(USN), KeyToString(DTIN,  StringDateMode.yyyyMMddHHmmss), KeyToString(IPADDR), KeyEnumToString(FST)
            };
        }

        public override void MapKeys(string[] keys)
        {
            USN = ToStringKey(keys[0]);
            DTIN = ToDateTimeKey(keys[1], StringDateMode.yyyyMMddHHmmss);
            IPADDR = ToStringKey(keys[2]);
            FST = ToEnumKey<TrnLoginResult>(keys[3]).Value;
        }

        public override bool IsValid()
        {
            return IsKeyValid(USN) && IsKeyValid(DTIN) && IsKeyValid(IPADDR) && IsKeyValid(FST);
        }
    }

    /// <summary>
    /// Login Access Log
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class LGNACL : LGNACLKEY, ITrnModel
    {
        /// <summary>
        /// Hierarchy ID
        /// </summary>
        public string IDH { get; set; }

        /// <summary>
        /// Key table LGN
        /// </summary>
        public string KLGN { get; set; }
    }
}