using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDROP
{
    /// <summary>
    /// Work Force Data Reading Order Processing table
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_WFDROP : M_WFDROKEY, ITrnModel
    {
        /// <summary>
        /// Data reading Campaign Key M_WFDRCAM
        /// </summary>
        public string KWFDR { get; set; }

        /// <summary>
        /// Overall status: N = New (to be download), W = Download on the handheld, R = outcome received (to be processed)
        /// </summary>
        public MdmWorkForceDataReadingOrderStatusProcessing FST { get; set; }

        /// <summary>
        /// Serial
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// Codice PDR/POD/PDP
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Sampling date(yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? DTCL { get; set; }

        /// <summary>
        /// Reading type: VTR, VTM, VTE, ecc
        /// </summary>
        public MdmReadingMeasureType? TYPL { get; set; }

        /// <summary>
        /// Type(C = Chiusura mese/Monthly, I = Istantanea/Instantaneous, G= Giornaliera/Daily)
        /// </summary>
        public MdmReadingType? TLE { get; set; }

        /// <summary>
        /// Origin (SPA = Supply Activation, SAA = Supply Activation Post Arrearage, SPD = Supply Disconnection, SRA = Supply Reduction, ACT = Account Transfer, PRO = Device Reprogramming, INS = Installation, REM = Removal, DRE = Data Reading, OUS = Spontaneous, CDV = ContractDataVariations)
        /// </summary>
        public MdmReadingOrigin? TSRC { get; set; }

        /// <summary>
        /// Total Value
        /// </summary>
        public double? VTOT { get; set; }

        /// <summary>
        /// Donwload date on the handheld (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTD { get; set; }

        /// <summary>
        /// Outcome received date (yyyyMMddHHmmss) 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTO { get; set; }

        /// <summary>
        /// Request content (serialized Json)  (WorkForceDataReadingOrderRequestV1)
        /// </summary>
        public string DAT { get; set; }

        /// <summary>
        /// Outcome content (serialized Json) 
        /// </summary>
        public string DATOR { get; set; }

        /// <summary>
        /// Creation date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Last editing operator 
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Last editing date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UPD { get; set; }

        /// <summary>
        /// Marking timestamp (format yyMMddHHmmssfff)
        /// </summary>
        public long? PTAG { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(FST), FST)
                .Add(nameof(KWFDR), KWFDR)
                .Add(nameof(CODMSE), CODMSE)
                .Add(nameof(DTCL), DTCL)
                .Add(nameof(TYPL), TYPL)
                .Add(nameof(TLE), TLE)
                .Add(nameof(VTOT), VTOT)
                .Add(nameof(DTD), DTD)
                .Add(nameof(DTO), DTO)
                .Add(nameof(DAT), DAT)
                .Add(nameof(DATOR), DATOR)
                .Add(nameof(UCD), UCD)
                .Add(nameof(UPS), UPS)
                .Add(nameof(UPD), UPD);
        }


    }


    [ExcludeFromCodeCoverage]
    public class M_WFDROP_Finalize : M_WFDROKEY

    {
        /// <summary>
        /// Data reading Campaign Key M_WFDRCAM
        /// </summary>
        public string KWFDR { get; set; }

        /// <summary>
        /// Sampling date(yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? DTCL { get; set; }

        /// <summary>
        /// Reading type: VTR, VTM, VTE, ecc
        /// </summary>
        public MdmReadingMeasureType? TYPL { get; set; }

        /// <summary>
        /// Type(C = Chiusura mese/Monthly, I = Istantanea/Instantaneous, G= Giornaliera/Daily)
        /// </summary>
        public MdmReadingType? TLE { get; set; }

        /// <summary>
        /// Origin (SPA = Supply Activation, SAA = Supply Activation Post Arrearage, SPD = Supply Disconnection, SRA = Supply Reduction, ACT = Account Transfer, PRO = Device Reprogramming, INS = Installation, REM = Removal, DRE = Data Reading, OUS = Spontaneous, CDV = ContractDataVariations)
        /// </summary>
        public MdmReadingOrigin? TSRC { get; set; }

        /// <summary>
        /// Total Value
        /// </summary>
        public double? VTOT { get; set; }
               
        /// <summary>
        /// Outcome content (serialized Json) 
        /// </summary>
        public string DATOR { get; set; }

    }

}