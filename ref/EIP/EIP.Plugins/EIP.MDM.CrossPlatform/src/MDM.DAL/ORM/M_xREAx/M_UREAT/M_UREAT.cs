using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT
{
    [ExcludeFromCodeCoverage]
    public class M_UREATKEY : TrnModelKey
    {
        public const string Code = "M_UREATKEY";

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
    public class M_UREAT : M_UREATKEY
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
        /// Sampling date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTCL { get; set; }

        /// <summary>
        /// Physical Quantity
        /// </summary>
        public MdmReadingMeasureType TYPL { get; set; }

        /// <summary>
        /// Type
        /// </summary>
        public MdmReadingType TLE { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public MdmReadingValidity FVAL { get; set; }

        /// <summary>
        /// Status details
        /// </summary>
        public string FVALD { get; set; }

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
