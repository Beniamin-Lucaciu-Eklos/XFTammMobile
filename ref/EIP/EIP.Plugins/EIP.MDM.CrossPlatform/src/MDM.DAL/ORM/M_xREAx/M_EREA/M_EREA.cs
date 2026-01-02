using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    [ExcludeFromCodeCoverage]
    public class M_EREAKEY : TrnModelKey
    {
        public const string Code = "M_EREAKEY";

        protected override string GetCode() { return Code; }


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
    public class M_EREA : M_EREAKEY, ITrnModel
    {
        /// <summary>
        /// Serial Number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// Telereading ID
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Sampling date (yyyyMMddHHmm)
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
        /// Order Index
        /// </summary>
        public int? ORDC { get; set; }

        /// <summary>
        /// Marking timestamp (format yyMMddHHmmssfff)
        /// </summary>
        public long? PTAG { get; set; }

        /// <summary>
        /// RequestID
        /// </summary>     
        [StringGuid]
        public Guid? REQID { get; set; }

        public M_EREA()
        {
        }

      
    }

    [ExcludeFromCodeCoverage]
    public class M_EREAImported : M_EREA
    {
        /// <summary>
        /// Import Outcome
        /// </summary>
        public MdmDataImportOutcome IMPRES { get; set; }
    }

    public class M_EREARaw : M_EREA, ITrnModel
    {
        /// <summary>
        /// Linked Company (if not found '####')
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Linked Meter (if not found '######')
        /// </summary>
        public string KSE { get; set; }
    }
}