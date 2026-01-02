using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    [ExcludeFromCodeCoverage]
    public class M_ICOMDPHKEY : TrnModelKey
    {
        public const string Code = nameof(M_ICOMDPHKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// KID
        /// </summary>
        public long KID { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(KID)
            };
        }

        public override void MapKeys(string[] keys)
        {
            KID = ToLongKey(keys[0]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(KID);
        }
    }

    /// <summary>
    /// Device Communication Parameters
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_ICOMDPH : M_ICOMDPHKEY, ITrnModel
    {

        /// <summary>
        /// ID (from M_ICOMDP)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// Processing date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTP { get; set; }

        /// <summary>
        /// Original Status: N: New, I: Imported into reporting table, A: Processed alarms, F: Final status (imported and processed)
        /// </summary>
        public MdmDeviceCommunicationStatus FSTO { get; set; }

        /// <summary>
        /// New  Status: N: New, I: Imported into reporting table, A: Processed alarms, F: Final status (imported and processed)
        /// </summary>
        public MdmDeviceCommunicationStatus FSTN { get; set; }

        /// <summary>
        /// Communication Date (yyyyMMdd)
        /// </summary>
        public string DC { get; set; }

        /// <summary>
        /// Communication Time (HHmmss)
        /// </summary>
        public string TC { get; set; }

        /// <summary>
        /// Source (Telereading Id or Supply Point Code or Ip address, when applicable)
        /// </summary>
        public string SRC { get; set; }

        /// <summary>
        /// Linked Company (if not found '####')
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Linked Meter (if not found '######')
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Result (Success/Failed/PartialSuccess)
        /// </summary>
        public MdmDeviceCommunicationResult FSTC { get; set; }
    }
}
