using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG
{
    [ExcludeFromCodeCoverage]
    public class M_MOBLOGKEY : TrnModelKey
    {
        public const string Code = "M_MOBLOGKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Device ID
        /// </summary>
        public string DEVICEID { get; set; }

        /// <summary>
        /// Log timestamp
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTIN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(DEVICEID), KeyToString(DTIN, StringDateMode.yyyyMMddHHmmss) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            DEVICEID = ToStringKey(keys[1]);
            DTIN = ToDateTimeKey(keys[2], StringDateMode.yyyyMMddHHmmss);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(DEVICEID) && IsKeyValid(DTIN);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_MOBLOG : M_MOBLOGKEY, ITrnModel
    {
        /// <summary>
        /// Version
        /// </summary>
        public string APPV { get; set; }

        /// <summary>
        /// Platform
        /// </summary>
        public TammMobilePlatform PLATFORM { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [Column(DbType.String)]
        public string DES { get; set; }

        /// <summary>
        /// Log type
        /// </summary>
        public TammMobileLogKind TLOG { get; set; }

        /// <summary>
        /// Log detail type
        /// </summary>
        public TammMobileActivityKind TDLOG { get; set; }

        /// <summary>
        /// Last change operator
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Key table M_MOBHHT 
        /// </summary>
        public string KHHT { get; set; }

        /// <summary>
        /// Log Result: K = Ko, O = Ok  (see <see cref="TammMobileLogResult"/>)
        /// </summary>
        public TammMobileLogResult? FST { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind? KS { get; set; }

        /// <summary>
        /// Target Type: 'G' = GdM, 'Y' = Gateway, 'L' = DataLogger, NULL otherwise (see <see cref="TammMobileDeviceKind>)
        /// </summary>
        public TammMobileDeviceKind? TTYP { get; set; }

        /// <summary>
        /// Target Id (depending on TTYP: if meter => CODMSE, etc)
        /// </summary>
        public string TID { get; set; }

        /// <summary>
        /// Source type: P = Process, W = Work force order, S = Stand alone activity, NULL otherwise (see <see cref="TammMobileHandHeldRequestSource>)
        /// </summary>
        public TammMobileHandHeldRequestSource? SRC { get; set; }

        /// <summary>
        /// Supply point Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Key table OPE
        /// </summary>
        public string KOP { get; set; }

        /// <summary>
        /// Request content data (serialized JSON request)
        /// </summary>
        [Column(DbType.String)]
        public string DAT { get; set; }

        /// <summary>
        /// Activity Code (see <see cref="MdmWorkOrderCode"/>) (depending on SRC: P-> M_PROC.ACTC , W -> M_WFO.ACTC, NULL otherwise)
        /// </summary>
        public MdmInternalWorkOrderCode? ACTC { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(PLATFORM), PLATFORM)
                .Add(nameof(DES), DES)
                .Add(nameof(TLOG), TLOG)
                .Add(nameof(TDLOG), TDLOG)
                .Add(nameof(UPS), UPS);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_MOBLOGEx : M_MOBLOG
    {
        /// <summary>
        /// Company description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }
    }
}
