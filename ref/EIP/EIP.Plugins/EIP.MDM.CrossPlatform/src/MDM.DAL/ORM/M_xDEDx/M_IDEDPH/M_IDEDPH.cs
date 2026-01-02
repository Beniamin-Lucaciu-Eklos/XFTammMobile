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
    public class M_IDEDPHKEY : TrnModelKey
    {
        public const string Code = nameof(M_IDEDPHKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// ID (from M_IDEDP)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// ID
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

    /// <summary>
    /// Internal Device Data Processing History
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_IDEDPH : M_IDEDPHKEY, ITrnModel
    {
        /// <summary>
        /// Processing date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTP { get; set; }

        /// <summary>
        /// Original Status: see <see cref="MdmInternalDeviceDataStatus"/>
        /// Status: N = to import into reporting table, I= Imported into reporting table
        /// </summary>
        public MdmInternalDeviceDataStatus FSTO { get; set; }

        /// <summary>
        /// New Status: see <see cref="MdmInternalDeviceDataStatus"/>
        /// Status: I= Imported into reporting table, A = Processed alarms, F= Final status (imported and processed)
        /// </summary>
        public MdmInternalDeviceDataStatus FSTN { get; set; }

        /// <summary>
        /// Linked Company (if not found '####')
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Linked Meter (if not found '######')
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Parameter Code
        /// </summary>
        public string CODE { get; set; }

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

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(VAL), VAL);
        }
    }
}
