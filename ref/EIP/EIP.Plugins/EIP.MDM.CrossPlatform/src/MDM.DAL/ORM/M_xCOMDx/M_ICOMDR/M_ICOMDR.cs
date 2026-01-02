using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{

    [ExcludeFromCodeCoverage]
    public class M_ICOMDRKEY : TrnModelKey
    {
        public const string Code = nameof(M_ICOMDRKEY);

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
    /// Internal Rejected Device Communication session statistic
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_ICOMDR : M_ICOMDRKEY, ITrnModel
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
        /// Communication status (O = Success, N = Partial Success, K = Failed-Communication attempt)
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
        /// Importing timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTIM { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ICOMDREx : M_ICOMDR
    {
        /// <summary>
        /// (SINFO) - Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// (MSE) - Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// (MSE) - Serial Number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// (MSE) - ???
        /// </summary>
        public string TYP { get; set; }

        /// <summary>
        /// (MSE) - For Gas service only: 'C' = Integrated meter, NULL = mechanical
        /// </summary>
        public string FTYM { get; set; }

        /// <summary>
        /// (MSE) - Meter status
        /// </summary>
        public MdmDeviceStatusKind FMS { get; set; }

        /// <summary>
        /// (MSE) - Model
        /// </summary>
        public string MOM { get; set; }

        /// <summary>
        /// (MSE) - Brand
        /// </summary>
        public string MAM { get; set; }

        /// <summary>
        /// (MSE) - Class
        /// </summary>
        public double? CLM { get; set; }

        /// <summary>
        /// (MSE) - Flow min
        /// </summary>
        public double? POI { get; set; }

        /// <summary>
        /// (MSE) - Flow max
        /// </summary>
        public double? POM { get; set; }

        /// <summary>
        /// (MSE) - Number of digits
        /// </summary>
        public int? NCM { get; set; }

        /// <summary>
        /// (MSE) - Number of decimal digits
        /// </summary>
        public double? NDM { get; set; }

        /// <summary>
        /// (MSE) - Protocol
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// (MSE) - TAMM Telereading field
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// (XLUT) - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }

        /// <summary>
        /// Funct(MSE.MAM + MSE.MOM) -> Model / Brand
        /// </summary>
        public string BRAND_MODEL { get; set; }

        /// <summary>
        /// (MTM) - ???
        /// </summary>
        public string TTM { get; set; }

        /// <summary>
        /// (KMTE) - ???
        /// </summary>
        public string CODMTE { get; set; }

        /// <summary>
        /// (M_IDEDC) - Current Firmware version
        /// </summary>
        [Column(DbType.String)]
        public string VF { get; set; }

        /// <summary>
        /// (UTE) - User - ref Key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// (UTE) - User - Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (UTE) - User - Description
        /// </summary>
        public string DUT { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (UTU) - Final User - Key
        /// </summary>
        public string KUU { get; set; }

        /// <summary>
        /// (UFI) - Final User - key
        /// </summary>
        public string KUF { get; set; }

        /// <summary>
        /// (UFI) - Final User Code
        /// </summary>
        public string CODUU { get; set; }

        /// <summary>
        /// Funct(UTU.DUU or UFI.FTU + UFI.RAG + UFI.COG + UFI.NOM) -> Final User - Description
        /// </summary>
        [Column(DbType.String)]
        public string DESCR { get; set; }
    }
}
