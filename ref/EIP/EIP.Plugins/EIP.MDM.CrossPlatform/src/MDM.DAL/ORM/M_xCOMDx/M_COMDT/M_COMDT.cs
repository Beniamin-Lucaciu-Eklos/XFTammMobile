using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    [ExcludeFromCodeCoverage]
    public class M_COMDTKEY : TrnModelKey
    {
        public const string Code = "M_COMDTKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KCOMDT { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KCOMDT) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KCOMDT = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KCOMDT);
        }
    }

    /// <summary>
    /// Device Communication Test
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_COMDT : M_COMDTKEY, ITrnModel
    {
        /// <summary>
        /// Source
        /// </summary>
        public MdmDeviceCommunicationTestSource RSRC { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public MdmDeviceCommunicationTestStatus FST { get; set; }

        /// <summary>
        /// Key PLG
        /// </summary>
        public string KPL { get; set; }

        /// <summary>
        /// Ticket for HES request
        /// </summary>
        public string HESTKT { get; set; }

        /// <summary>
        /// Remote Reading ID
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Hes Protocol code
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// Request content data
        /// </summary>
        public string DAT { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTC { get; set; }

        /// <summary>
        /// Communication source
        /// </summary>
        public string CSRC { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? DTE { get; set; }

        /// <summary>
        /// Result (Success/Failed/PartialSuccess)
        /// </summary>
        public MdmDeviceCommunicationResult? FSTC { get; set; }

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
        /// Creation Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Creation Operator
        /// </summary>
        [StringTruncate(16)]
        public string UCS { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_COMDTEx : M_COMDT, ITrnModel
    {
        /// <summary>
        /// Company Description
        /// </summary>
        public string DNE1;

        /// <summary>
        /// Hes Plugin Description
        /// </summary>
        public string DPL;
    }

    [ExcludeFromCodeCoverage]
    public class M_COMDT_UPDATE
    {
        /// <summary>
        /// Status
        /// </summary>
        public MdmDeviceCommunicationTestStatus FST { get; set; }

        /// <summary>
        /// Communication source
        /// </summary>
        public string CSRC { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? DTE { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? DTC { get; set; }

        /// <summary>
        /// Result (Success/Failed/PartialSuccess)
        /// </summary>
        public MdmDeviceCommunicationResult? FSTC { get; set; }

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
    }
}