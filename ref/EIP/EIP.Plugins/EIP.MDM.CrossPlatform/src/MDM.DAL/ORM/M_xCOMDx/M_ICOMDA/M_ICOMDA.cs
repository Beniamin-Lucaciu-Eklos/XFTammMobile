using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    [ExcludeFromCodeCoverage]
    public class M_ICOMDAKEY : TrnModelKey
    {
        public const string Code = nameof(M_ICOMDAKEY);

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

    /// <summary>
    /// Device Communication Parameters for alarm processing
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_ICOMDA : M_ICOMDAKEY, ITrnModel
    {
        /// <summary>
        /// Start date (yyyyMMddHHmmss): the record can be processed starting from this date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTS { get; set; }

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

        /// <summary>
        /// Communication severity (O = OK, F = HostDisconnected, T = HostNotResponding, S = InternalError, A = MalformedPacket, N = NoAnswer, L = RejectedRequest, K = SecurityError, M = SecurityMissing, P = UnknownDevice, W = WarningUserCode, C = ModemNoCarrier, R = ModemNoAnswer, B = ModemBusy)
        /// </summary>
        public MdmDeviceCommunicationFailReason? GRA { get; set; }

        /// <summary>
        /// Communication Mode (P = Primary, B = Backup, A = Async.)             
        /// </summary>
        public MdmDeviceCommunicationMode? MOD { get; set; }

        /// <summary>
        /// Num packets received
        /// </summary>
        public int? PRX { get; set; }

        /// <summary>
        /// Num packets sent
        /// </summary>
        public int? PTX { get; set; }

        /// <summary>
        /// Num bytes received
        /// </summary>
        public int? BRX { get; set; }

        /// <summary>
        /// Num bytes sent
        /// </summary>
        public int? BTX { get; set; }

        /// <summary>
        /// Duration(in seconds)
        /// </summary>
        public int? DUR { get; set; }

        /// <summary>
        /// Bookmark: last strategy section passed(before comm. closure, e.g.timeout)
        /// </summary>
        public HesStrategyStepKind? BMK { get; set; }

        /// <summary>
        /// Ticket linked to HES request
        /// </summary>
        [StringTruncate(36)]
        public string HESTKT { get; set; }

        /// <summary>
        /// Marking timestamp (format yyMMddHHmmssfff)
        /// </summary>
        public Int64? PTAG { get; set; }

        /// <summary>
        /// Creation date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ICOMDA_KS : M_ICOMDA
    {
        /// <summary>
        /// Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind KS { get; set; }
    }
}

