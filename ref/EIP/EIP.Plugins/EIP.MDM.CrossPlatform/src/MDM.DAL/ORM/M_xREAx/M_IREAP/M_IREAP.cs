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
    public class M_IREAPKEY : TrnModelKey
    {
        public const string Code = nameof(M_IREAPKEY);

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

    [ExcludeFromCodeCoverage]
    public class M_IREAP : M_IREAPKEY, ITrnModel
    {
        /// <summary>
        /// Status: N= New, V= Validated, I= Imported into reporting table, E= Imported into export table, F= Final status (imported and processed)
        /// </summary>
        public MdmReadingStatus FST { get; set; }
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
        /// <summary>
        /// Origin (SPA = Supply Activation, SAA = Supply Activation Post Arrearage, SPD = Supply Disconnection, SRA = Supply Reduction, ACT = Account Transfer, PRO = Device Reprogramming, INS = Installation, REM = Removal, DRE = Data Reading, OUS = Spontaneous)
        /// </summary>
        public MdmReadingOrigin TSRC { get; set; }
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
        /// Pre-validation result
        /// </summary>
        public MdmReadingPrevalidationResult? FSTPV { get; set; }
        /// <summary>
        /// Pre-validation Date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTPV { get; set; }
        /// <summary>
        /// RequestID
        /// </summary>     
        [StringGuid]
        public Guid? REQID { get; set; }

        /// <summary>
        /// Order Index
        /// </summary>
        public int? ORDC { get; set; }
        /// <summary>
        /// Marking timestamp (format yyMMddHHmmssfff)
        /// </summary>
        public long? PTAG { get; set; }
        /// <summary>
        /// Creation date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        public static implicit operator M_IREA(M_IREAP ireap)
        {
            if (ireap == null)
                return null;

            return new M_IREA
            {
                IDN = ireap.IDN,
                KSE = ireap.KSE,
                DTE = ireap.DTE,
                DTCL = ireap.DTCL,
                DTIM = DateTime.Now,
                DTPV = ireap.DTPV,
                FSTPV = ireap.FSTPV,
                FVAL = ireap.FVAL,
                FVALD = ireap.FVALD,
                RSRC = ireap.RSRC,
                TLE = ireap.TLE,
                TSRC = ireap.TSRC,
                TYPL = ireap.TYPL,
                VR1 = ireap.VR1,
                VR2 = ireap.VR2,
                VR3 = ireap.VR3,
                VR4 = ireap.VR4,
                VR5 = ireap.VR5,
                VR6 = ireap.VR6,
                VTOT = ireap.VTOT
            };
        }
    }

    [ExcludeFromCodeCoverage]
    // Subset of M_IREAP. See M_IREAP for fields descriptions.
    public class M_IREAP_INSERT : M_IREAPKEY, ITrnModel
    {
        public MdmReadingStatus FST { get; set; }
        public string IDN { get; set; }
        public string KSE { get; set; }
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTCL { get; set; }
        public MdmReadingMeasureType TYPL { get; set; }
        public MdmReadingType TLE { get; set; }
        public MdmReadingOrigin TSRC { get; set; }
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTE { get; set; }
        public MdmReadingValidity FVAL { get; set; }
        public string FVALD { get; set; }
        public MdmExternalDataSource RSRC { get; set; }
        public double VTOT { get; set; }
        public double? VR1 { get; set; }
        public double? VR2 { get; set; }
        public double? VR3 { get; set; }
        public double? VR4 { get; set; }
        public double? VR5 { get; set; }
        public double? VR6 { get; set; }
        [StringGuid]
        public Guid? REQID { get; set; }
        public int? ORDC { get; set; }
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UCD { get; set; }
    }
}