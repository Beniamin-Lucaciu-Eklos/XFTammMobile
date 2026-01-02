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
    public class M_EDEDRKEY : TrnModelKey
    {
        public const string Code = "M_EDEDRKEY";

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

    /// <summary>
    /// Rejected Device Parameters
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_EDEDR : M_EDEDRKEY, ITrnModel
    {
        /// <summary>
        /// Parameter Code
        /// </summary>
        public string CODE { get; set; }

        /// <summary>
        /// Serial Number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// Telereading ID
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Sampling timestamp (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTA { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Storage type (H = History, C = Changes)
        /// </summary>
        public MdmDeviceDataStorageKind TSTORE { get; set; }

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
        /// Creation date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(VAL), VAL);
        }
    }
}
