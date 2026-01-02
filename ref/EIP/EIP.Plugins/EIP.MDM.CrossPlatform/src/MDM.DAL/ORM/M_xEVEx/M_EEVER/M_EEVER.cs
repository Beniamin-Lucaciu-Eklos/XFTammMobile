using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    [ExcludeFromCodeCoverage]
    public class M_EEVERKEY : TrnModelKey
    {
        public const string Code = nameof(M_EEVERKEY);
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
    public class M_EEVER : M_EEVERKEY, ITrnModel
    {
        /// <summary>
        /// Event timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Serial
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// Telereading ID
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Event Global ID
        /// </summary>
        public int EGID { get; set; }

        /// <summary>
        /// Manufacturer event code
        /// </summary>
        public string MCODE { get; set; }

        /// <summary>
        /// Event Queue (M=Metrological, N=Non metrological)
        /// </summary>
        public MdmDeviceEventQueue EQUE { get; set; }

        /// <summary>
        ///  Manufacturer event description
        /// </summary>
        public string MDES { get; set; }

        /// <summary>
        ///  Timing(S= Snapshot date, I= Start, F = End)
        /// </summary>
        public MdmDeviceEventTiming TMG { get; set; }

        /// <summary>
        /// Receiving date(yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTR { get; set; }

        /// <summary>
        ///  --Source(H = HES, M = Mobile)
        /// </summary>      
        public MdmExternalDataSource RSRC { get; set; }

        /// <summary>
        /// Hes-Device Communication Date(Key M_ICOMD)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTC { get; set; }

        /// <summary>
        /// Further info
        /// </summary>
        public string FINFO { get; set; }

        /// <summary>
        /// Event progressive value
        /// </summary>
        public long? PROG { get; set; }

        /// <summary>
        /// Verification date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTV { get; set; }

        /// <summary>
        /// Marker for scheduler processes
        /// </summary>
        public long PTAG { get; set; }

        /// <summary>
        /// Creation timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }
    }
}
