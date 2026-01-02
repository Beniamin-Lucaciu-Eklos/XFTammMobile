using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    [ExcludeFromCodeCoverage]
    public class M_IDEDKEY : TrnModelKey
    {
        public const string Code = "M_IDEDKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Serial Number
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Telereading ID
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Sampling timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTA { get; set; }

        /// <summary>
        /// Data code (PDM = Supply point code, OFG = End of day, APN = Gprs Apn, TELNUM = Phone number, PHESREF = Primary Hes reference, SHESREF = Secondary Hes reference, FWVERS = Firmware version, AUTOCONN = Autoconnect calling window, RADSIG = Radio signal strength, RADCH = Radio channel, PUSHCFG = Push Setup, GASCFG = Gas parameters, MODEMCFG = Modem configuration, VALCFG = Valve configuration, BATTST = Battery status, DIAG = Diagnostics, FWUPDST = Firmware update status, CLKMSLG = Clock misalignment, INSTST = Installation status, REACHST = Reachability status, VALST = Valve state, TARCFG = Tariff configuration)
        /// </summary>
        public string CODE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KSE), KeyToString(DTA, StringDateMode.yyyyMMddHHmmss), KeyToString(CODE)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KSE = ToStringKey(keys[1]);
            DTA = ToDateTimeKey(keys[2], StringDateMode.yyyyMMddHHmmss);
            CODE = ToStringKey(keys[3]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KSE) && IsKeyValid(DTA) && IsKeyValid(CODE);
        }
    }

    /// <summary>
    /// Device Parameters
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_IDED : M_IDEDKEY, ITrnModel
    {

        /// <summary>
        /// Last refresh date (format yyyyMMddHHmmss)          
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTU { get; set; }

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
        /// Data category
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
        /// Last update date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UPD { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(VAL), VAL);
        }
    }

    //TODO : cambiare nome in M_IDEDforDeviceData
    [ExcludeFromCodeCoverage]
    public class M_IDEDEx : M_IDED
    {
        /// <summary>
        /// (SINFO) - Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// (MSE) - Serial Number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// (MSE) - ???
        /// </summary>
        public string TYP { get; set; }

        /// <summary>
        /// (MSE) - For Gas service only: 'C' = Integrated meter, NULL = mechanical
        /// </summary>
        public string FTYM { get; set; }

        /// <summary>
        /// (MSE) - Meter status
        /// </summary>
        public MdmDeviceStatusKind FMS { get; set; }

        /// <summary>
        /// (MSE) - Model
        /// </summary>
        public string MOM { get; set; }

        /// <summary>
        /// (MSE) - Brand
        /// </summary>
        public string MAM { get; set; }

        /// <summary>
        /// (MSE) - Class
        /// </summary>
        public double? CLM { get; set; }

        /// <summary>
        /// (MSE) - Flow min
        /// </summary>
        public double? POI { get; set; }

        /// <summary>
        /// (MSE) - Flow max
        /// </summary>
        public double? POM { get; set; }

        /// <summary>
        /// (MSE) - Number of digits
        /// </summary>
        public int? NCM { get; set; }

        /// <summary>
        /// (MSE) - TAMM Telereading field
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// (XLUT) - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }

        /// <summary>
        /// Funct(MSE.MAM + MSE.MOM) -> Model / Brand
        /// </summary>
        public string BRAND_MODEL { get; set; }

        /// <summary>
        /// (MTM) - ???
        /// </summary>
        public string TTM { get; set; }

        /// <summary>
        /// (KMTE) - ???
        /// </summary>
        public string CODMTE { get; set; }

        /// <summary>
        /// (M_IDEDC) - Current Firmware version
        /// </summary>
        [Column(DbType.String)]
        public string VF { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_IDEDExEx : M_IDEDEx
    {
        /// <summary>
        /// (UTE) - User - ref Key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// (UTE) - User - Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (UTE) - User - Description
        /// </summary>
        public string DUT { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (MSE) - Number of decimal digits
        /// </summary>
        public double? NDM { get; set; }

        /// <summary>
        /// (MSE) - Protocol
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// (UTU) - Final User - Key
        /// </summary>
        public string KUU { get; set; }

        /// <summary>
        /// (UFI) - Final User - key
        /// </summary>
        public string KUF { get; set; }

        /// <summary>
        /// (UFI) - Final User Code
        /// </summary>
        public string CODUU { get; set; }

        /// <summary>
        /// Funct(UTU.DUU or UFI.FTU + UFI.RAG + UFI.COG + UFI.NOM) -> Final User - Description
        /// </summary>
        [Column(DbType.String)]
        public string DESCR { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_IDED_ForChangesUpdate
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Telereading ID
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Sampling timestamp (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTA { get; set; }

        /// <summary>
        /// Parameter Code
        /// </summary>
        public string CODE { get; set; }

        /// <summary>
        /// Last refresh date (format yyyyMMddHHmmss)          
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTU { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// (Raw) Value
        /// </summary>
        [Column(DbType.String)]
        public string VAL { get; set; }
    }
}

