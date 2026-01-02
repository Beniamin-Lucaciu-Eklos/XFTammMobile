using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_IREE
{
    [ExcludeFromCodeCoverage]
    public class M_IREEKEY : TrnModelKey
    {
        public const string Code = "M_IREEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company Id
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN),
                KeyToString(ID)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            ID = ToLongKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(ID);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_IREE : M_IREEKEY, ITrnModel
    {


        /// <summary>
        /// reading ID
        /// </summary>
        public string IDR { get; set; }

        /// <summary>
        /// Key MSE 
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Sampling date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTL { get; set; }

        /// <summary>
        /// Sampling time (HHmm)
        /// </summary>
        public string HML { get; set; }
        /// <summary>
        /// Reading type: VTR, VTM, VTE, ecc
        /// </summary>
        public MdmReadingMeasureType TYPL { get; set; }

        /// <summary>
        /// Type(C = Chiusura mese/Monthly, I = Istantanea/Instantaneous, G= Giornaliera/Daily)
        /// </summary>
        public MdmReadingType TLE { get; set; }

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
        /// Origin (SPA = Supply Activation, SPD = Supply Disconnection, SRA = Supply Reduction, ACT = Account Transfer, PRO = Device Reprogramming, INS = Installation, REM = Removal, DRE = Data Reading, OUS = Spontaneous, CDV = ContractDataVariations)
        /// </summary>
        public MdmReadingOrigin TSRC { get; set; }

        /// <summary>
        /// Reading rebuilt - X = Current row originates in the Machine Learning System, Null otherwise
        /// </summary>
        [StringBool()]
        public bool? RRBL { get; set; }

        /// <summary>
        /// X = Current row is the “active” version, Null otherwise
        /// </summary>
        [StringBool()]
        public bool? FACT { get; set; }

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
        ///reation timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public string UCD { get; set; }

        /// <summary>
        /// Modification timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public string UPD { get; set; }

        /// <summary>
        /// X = Invertion Physical Quantity
        /// </summary>
        [StringBool]
        public bool? FXC { get; set; }
        public M_IREE()
        {
        }
    }

}
