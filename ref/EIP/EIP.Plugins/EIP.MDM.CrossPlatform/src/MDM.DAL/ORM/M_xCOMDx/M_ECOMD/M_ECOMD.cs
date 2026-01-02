using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    [ExcludeFromCodeCoverage]
    public class M_ECOMDKEY : TrnModelKey
    {
        public const string Code = "M_ECOMDKEY";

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
    /// Device Raw communications 
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_ECOMD : M_ECOMDKEY, ITrnModel
    {
        /// <summary>
        /// Communication Date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTC { get; set; }

        /// <summary>
        /// Source (Telereading Id or Supply Point Code or Ip address, when applicable)
        /// </summary>
        public string SRC { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? DTE { get; set; }

        /// <summary>
        /// Communication status (O = Success, N = Partial Success, K = Failed)
        /// </summary>
        public MdmDeviceCommunicationResult FST { get; set; }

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
    }
}