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
    public class M_IREAPHKEY : TrnModelKey
    {
        public const string Code = nameof(M_IREAPHKEY);

        protected override string GetCode() { return Code; }
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// ID Processing
        /// </summary>
        public long KID { get; set; }
        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(ID), KeyToString(KID)
            };
        }
        public override void MapKeys(string[] keys)
        {
            ID = ToLongKey(keys[0]);
            KID = ToLongKey(keys[1]);
        }
        public override bool IsValid()
        {
            return IsKeyValid(ID) && IsKeyValid(KID);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_IREAPH : M_IREAPHKEY, ITrnModel
    {
        /// <summary>
        /// Sampling date(yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTP { get; set; }       
        /// <summary>
        /// Status ('N' = New, 'R' = To be sent, 'F' = Finalize)
        /// </summary>
        public MdmReadingStatus FSTO { get; set; }
        /// <summary>
        /// Status ('N' = New, 'R' = To be sent, 'F' = Finalize)
        /// </summary>
        public MdmReadingStatus FSTN { get; set; }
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
        /// Status(0 = Ok, 1 = Error, 2 = Null, etc.)
        /// </summary>
        public MdmReadingValidity? FVAL { get; set; } // added later in DB, it could be null
        /// <summary>
        /// Total Value
        /// </summary>
        public double? VTOT { get; set; } // added later in DB, it could be null
        /// <summary>
        /// RequestID
        /// </summary>
        [StringGuid]
        public Guid? REQID { get; set; }
    }
}