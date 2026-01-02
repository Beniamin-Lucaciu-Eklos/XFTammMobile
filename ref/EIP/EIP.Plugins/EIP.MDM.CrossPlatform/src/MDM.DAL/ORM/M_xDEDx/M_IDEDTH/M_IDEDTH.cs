using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.Tamm.Abstractions.Devices;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    [ExcludeFromCodeCoverage]
    public class M_IDEDTHKEY : TrnModelKey
    {
        public const string Code = nameof(M_IDEDTHKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(ID)
            };
        }

        public override void MapKeys(string[] keys)
        {
            ID = ToLongKey(keys[0]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(ID);
        }
    }

    /// <summary>
    /// (Internal) Exported Device data
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_IDEDTH : M_IDEDTHKEY, ITrnModel
    {
        /// <summary>
        /// Processing (exported) date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTP { get; set; }

        /// <summary>
        /// Destination type: D = MDMM, W = MDMW
        /// </summary>
        public MdmDeviceDataDestinationType TDEST { get; set; }

        /// <summary>
        /// Start date (yyyyMMddHHmm): the record can be sent starting from this date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTS { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Data code (PDM = Supply point code, OFG = End of day, APN = Gprs Apn, TELNUM = Phone number, PHESREF = Primary Hes reference, SHESREF = Secondary Hes reference, FWVERS = Firmware version, AUTOCONN = Autoconnect calling window, RADSIG = Radio signal strength, RADCH = Radio channel, PUSHCFG = Push Setup, GASCFG = Gas parameters, MODEMCFG = Modem configuration, VALCFG = Valve configuration, BATTST = Battery status, DIAG = Diagnostics, FWUPDST = Firmware update status, CLKMSLG = Clock misalignment, INSTST = Installation status, REACHST = Reachability status, VALST = Valve state, TARCFG = Tariff configuration)
        /// </summary>
        public string CODE { get; set; }

        /// <summary>
        /// Sampling timestamp (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTA { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Hes–Device Communication Date (Key M_ICOMD)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTC { get; set; }

        /// <summary>
        /// Source ('H' = HES, 'M' = Mobile, 'I' = Imported)
        /// </summary>
        public MdmExternalDataSource RSRC { get; set; }

        /// <summary>
        /// Source Type ('A' = Assumed, 'R' = Read)
        /// </summary>
        public MdmDataSourceKind TSRC { get; set; }

        /// <summary>
        /// Data Category (C = Device Configuration, M = Measure Configuration, D = Device Diagnostics, S = Measure Diagnostics, I = Device Info, T = Communication Info, X = Other Info)
        /// </summary>
        public MdmDeviceDataCategory CAT { get; set; }

        /// <summary>
        /// (Raw) Value
        /// </summary>
        [Column(DbType.String)]
        public string VAL { get; set; }

        /// <summary>
        /// Unit of measurement
        /// </summary>
        [Column(DbType.String)]
        public string UOM { get; set; }

        /// <summary>
        /// Request sent to external sw (could be serialized Json or Xml)
        /// </summary>
        [Column(DbType.String)]
        public string DATRS { get; set; }

        /// <summary>
        /// Outcome received from external sw (could be serialized Json or Xml)
        /// </summary>
        [Column(DbType.String)]
        public string DATOR { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(VAL), VAL);
        }
    }
}
