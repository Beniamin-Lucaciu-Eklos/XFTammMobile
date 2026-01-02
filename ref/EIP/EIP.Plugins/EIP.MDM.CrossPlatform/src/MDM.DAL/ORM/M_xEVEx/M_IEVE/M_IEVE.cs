using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    [ExcludeFromCodeCoverage]
    public class M_IEVEKEY : TrnModelKey
    {
        public const string Code = nameof(M_IEVEKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Event timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Event Global ID
        /// </summary>
        public MdmDeviceEvent EGID { get; set; }

        /// <summary>
        /// Manufacturer event code
        /// </summary>
        public string MCODE { get; set; }

        /// <summary>
        /// Event Queue (M=Metrological, N=Non metrological)
        /// </summary>
        public MdmDeviceEventQueue EQUE { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Meter Key
        /// </summary>
        public string KSE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(DTE, StringDateMode.yyyyMMddHHmmss)
                , KeyEnumToString(EGID)
                , KeyToString(MCODE)
                , KeyEnumToString(EQUE)
                , KeyToString(IDN)
                , KeyToString(KSE)
            };
        }

        public override void MapKeys(string[] keys)
        {
            DTE = ToDateTimeKey(keys[0], StringDateMode.yyyyMMddHHmmss);
            EGID = ToEnumKey<MdmDeviceEvent>(keys[1]).Value;
            MCODE = ToStringKey(keys[2]);
            EQUE = ToEnumKey<MdmDeviceEventQueue>(keys[3]).Value;
            IDN = ToStringKey(keys[4]);
            KSE = ToStringKey(keys[5]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(DTE) && IsKeyValid(EGID) && IsKeyValid(MCODE) && IsKeyValid(EQUE) && IsKeyValid(IDN) && IsKeyValid(KSE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_IEVE : M_IEVEKEY
    {
        /// <summary>
        ///  UTE Key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        ///  Manufacturer event description
        /// </summary>
        public string MDES { get; set; }

        /// <summary>
        ///  Timing (S= Snapshot date, I= Start, F = End)
        /// </summary>
        public MdmDeviceEventTiming TMG { get; set; }

        /// <summary>
        ///  Source (H = HES, M = Mobile)
        /// </summary>      
        public MdmExternalDataSource RSRC { get; set; }

        /// <summary>
        /// Further info
        /// </summary>
        public string FINFO { get; set; }

        /// <summary>
        /// Receiving date(yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTR { get; set; }

        /// <summary>
        /// Hes-Device Communication Date(Key M_ICOMD)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTC { get; set; }

        /// <summary>
        /// Event progressive value
        /// </summary>
        public long? PROG { get; set; }

        /// <summary>
        /// Import timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTIM { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_IEVEEx : M_IEVE
    {
        /// <summary>
        /// (SINFO) - Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// (UTE) - User - code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (MSE) - Meter - Serial
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// (MSE) - Meter - Terelereading Id
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// (XLUT) - Meter - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }
    }
}
