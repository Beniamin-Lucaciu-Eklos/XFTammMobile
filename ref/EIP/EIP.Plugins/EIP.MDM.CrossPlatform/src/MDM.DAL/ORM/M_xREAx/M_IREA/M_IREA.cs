using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    [ExcludeFromCodeCoverage]
    public class M_IREAKEY : TrnModelKey
    {
        public const string Code = "M_IREAKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Sampling date(yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTCL { get; set; }

        /// <summary>
        /// Reading type: VTR, VTM, VTE, ecc
        /// </summary>
        public MdmReadingMeasureType TYPL { get; set; }

        /// <summary>
        /// Type(C = Chiusura mese/Monthly, I = Istantanea/Instantaneous, G= Giornaliera/Daily)
        /// </summary>
        public MdmReadingType TLE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KSE), KeyToString(DTCL, StringDateMode.yyyyMMddHHmm), KeyEnumToString(TYPL), KeyEnumToString(TLE)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KSE = ToStringKey(keys[1]);
            DTCL = ToDateTimeKey(keys[2], StringDateMode.yyyyMMddHHmm);
            TYPL = ToEnumKey<MdmReadingMeasureType>(keys[3]).Value;
            TLE = ToEnumKey<MdmReadingType>(keys[4]).Value;
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KSE) && IsKeyValid(DTCL) && IsKeyValid(TYPL) && IsKeyValid(TLE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_IREA : M_IREAKEY, ITrnModel
    {
        /// <summary>
        /// Receiving date(yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Status(0 = Ok, 1 = Error, 2 = Null, etc.)
        /// </summary>
        public MdmReadingValidity FVAL { get; set; }

        /// <summary>
        /// Prevalidation details
        /// </summary>
        public string FVALD { get; set; }

        /// <summary>
        /// Source (‘H’ = HES, ‘M’ = Mobile, ‘I’ = Imported)
        /// </summary>
        public MdmExternalDataSource RSRC { get; set; }

        /// <summary>
        /// Total Value
        /// </summary>
        public double VTOT { get; set; }

        /// <summary>
        /// Value Data Rate 1
        /// </summary>
        public double? VR1 { get; set; }

        /// <summary>
        /// Value Data Rate 2
        /// </summary>
        public double? VR2 { get; set; }

        /// <summary>
        /// Value Data Rate 3
        /// </summary>
        public double? VR3 { get; set; }

        /// <summary>
        /// Value Data Rate 4
        /// </summary>
        public double? VR4 { get; set; }

        /// <summary>
        /// Value Data Rate 5
        /// </summary>
        public double? VR5 { get; set; }

        /// <summary>
        /// Value Data Rate 6
        /// </summary>
        public double? VR6 { get; set; }

     

        /// <summary>
        /// Origin (SPA = Supply Activation, SAA = Supply Activation Post Arrearage, SPD = Supply Disconnection, SRA = Supply Reduction, ACT = Account Transfer, PRO = Device Reprogramming, INS = Installation, REM = Removal, DRE = Data Reading, OUS = Spontaneous, CDV = ContractDataVariations)
        /// </summary>
        public MdmReadingOrigin TSRC { get; set; }

    

        /// <summary>
        /// Pre-validation result
        /// </summary>
        public MdmReadingPrevalidationResult? FSTPV { get; set; }

        /// <summary>
        /// Pre-validation Date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTPV { get; set; }

        /// <summary>
        /// Importing timestamp (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTIM { get; set; }

        /// <summary>
        /// RequestID
        /// </summary>     
        [StringGuid]
        public Guid? REQID { get; set; }

        public M_IREA()
        {
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_IREAEx : M_IREA
    {
        public string CODUTE { get; set; }

        public string DUT { get; set; }

        public string CODMSE { get; set; }

        [Column(DbType.String)]
        public string DNE1 { get; set; }

        public string SIZE_CLASS { get; set; }
        public MdmDeviceStatusKind MSE_FMS { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_IREAPrepaymentBalance : M_IREAKEY
    {
        public string CODUTE { get; set; }

        public string DUT { get; set; }

        public string CODMSE { get; set; }

        public int? THRES { get; set; }

        public int? ATHRES { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTSC { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime ADTSC { get; set; }

        public int? ID1F1 { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? IDTCL { get; set; }

        public int? RD1F1 { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? RDTCL { get; set; }

        public int? UD1F1 { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? UDTCL { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_IREA_INSERT
    {
        public M_IREAKEY Key { get; set; }

        public DateTime Dte { get; set; }

        public MdmReadingValidity Fval { get; set; }

        public string Fvald { get; set; }

        public MdmExternalDataSource Rsrc { get; set; }

        public double Vtot { get; set; }

        public double? Vr1 { get; set; }

        public double? Vr2 { get; set; }

        public double? Vr3 { get; set; }

        public double? Vr4 { get; set; }

        public double? Vr5 { get; set; }

        public double? Vr6 { get; set; }

        public string Sent { get; set; }

        public string Fepush { get; set; }

        public MdmReadingOrigin Tsrc { get; set; }

    }
}