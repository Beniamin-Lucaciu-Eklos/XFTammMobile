using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.Tamm.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVET
{
    [ExcludeFromCodeCoverage]
    public class M_UEVETKEY : TrnModelKey
    {
        public const string Code = nameof(M_UEVETKEY);

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        public override bool IsValid()
        {
            return IsKeyValid(ID);
        }

        public override void MapKeys(string[] keys)
        {
            ID = ToLongKey(keys[0]);
        }

        protected override string GetCode()
        {
            return Code;
        }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(ID)
            };
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_UEVET : M_UEVETKEY
    {
        /// <summary>
        /// Destination type
        /// </summary>
        public MdmDeviceDataDestinationType TDEST { get; set; }

        /// <summary>
        /// Start date (yyyyMMddHHmm): the record can be sent starting from this date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTS { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Serial
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// Telereading ID
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Event timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Event Global ID
        /// </summary>
        public MdmDeviceEvent EGID { get; set; }

        /// <summary>
        /// Manufacturer event code
        /// </summary>
        public string MCODE { get; set; }

        /// <summary>
        /// Event Queue
        /// </summary>
        public MdmDeviceEventQueue EQUE { get; set; }

        /// <summary>
        /// Manufacturer event description
        /// </summary>
        public string MDES { get; set; }

        /// <summary>
        /// Timing
        /// </summary>
        public MdmDeviceEventTiming TMG { get; set; }

        /// <summary>
        /// Further info
        /// </summary>
        public string FINFO { get; set; }

        /// <summary>
        /// Event progressive value
        /// </summary>
        public long? PROG { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTR { get; set; }

        /// <summary>
        /// Source
        /// </summary>
        public MdmExternalDataSource RSRC { get; set; }

        /// <summary>
        /// Processing tag (calculated as a date in yyMMddHHmmssfff format)
        /// </summary>
        public long? PTAG { get; set; }

        /// <summary>
        /// Creation date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }
    }
}
