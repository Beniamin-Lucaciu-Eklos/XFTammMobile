using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTSTA
{
    [ExcludeFromCodeCoverage]
    public class UTSTAKEY : TrnModelKey
    {
        public const string Code = "UTSTAKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Flag origine del record
        /// </summary>
        public MdmSupplyPointStatusKind FSO { get; set; }

        /// <summary>
        /// Start Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTIN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUT), KeyEnumToString(FSO), KeyToString(DTIN, StringDateMode.yyyyMMdd) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUT = ToStringKey(keys[1]);
            FSO = ToEnumKey<MdmSupplyPointStatusKind>(keys[2]).Value;
            DTIN = ToDateTimeKey(keys[3], StringDateMode.yyyyMMdd);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUT) && IsKeyValid(FSO) && IsKeyValid(DTIN);
        }
    }

    [ExcludeFromCodeCoverage]
    public class UTSTA : UTSTAKEY, ITrnModel
    {
        /// <summary>
        /// End Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTEN { get; set; }

        /// <summary>
        /// 'M' manual, 'A' automatic , 'U' automatic updated
        /// </summary>
        public string TYP { get; set; }

        /// <summary>
        /// Note
        /// </summary>
        public string NTE { get; set; }

        /// <summary>
        /// Operator last edit
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Date last edit
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? UPD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class UTSTAEx : UTSTA
    {
        /// <summary>
        /// (UTE) - User - Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (UTE) - User - service
        /// </summary>
        public MdmServiceKind? KS { get; set; }
    }
}
