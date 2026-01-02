using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM
{
    [ExcludeFromCodeCoverage]
    public class M_CAMKEY : TrnModelKey
    {
        public const string Code = "M_CAMKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Campaign Key
        /// </summary>
        public string KCAM { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KCAM)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KCAM = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KCAM);
        }
    }

    /// <summary>
    /// Campaign (Massive work order)
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_CAM : M_CAMKEY, ITrnModel
    {
        /// <summary>
        /// Campaign Id
        /// </summary>
        public string CAMID { get; set; }

        /// <summary>
        /// Campaign Id of a Linked campaign
        /// </summary>
        public string CAMIDL { get; set; }

        /// <summary>
        /// Execution mode: W = Work force, R = Remote
        /// </summary>
        public MdmWorkOrderExecutionMode EXMD { get; set; }

        /// <summary>
        /// Source: R = Reti, E = Generic Erp, M = MDM, W = MDMW, D = MDMM (see <see cref="MdmErpCode>)"/> 
        /// </summary>
        public string SRC { get; set; }

        /// <summary>
        /// Activity Code (see <see cref="MdmWorkOrderCode"/>)
        /// </summary>
        public MdmInternalWorkOrderCode ACTC { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Start date, requested or effective, depending on activity code (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTS { get; set; }

        /// <summary>
        /// Due date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Finish date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTF { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public MdmMassiveWorkOrderStatus FST { get; set; }

        /// <summary>
        /// Request content data (serialized JSON request)
        /// </summary>
        public string DAT { get; set; }

        /// <summary>
        /// Creation operator
        /// </summary>
        [StringTruncate(16)]
        public string UCS { get; set; }

        /// <summary>
        /// Creation date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Last editing Operator 
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Last editing date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UPD { get; set; }

        /// <summary>
        /// Number of PdM
        /// </summary>
        public int? NPDM { get; set; }

        /// <summary>
        /// Number of processes Completed(M_PROC.FST= 'O')
        /// </summary>
        public int? NFSTO { get; set; }

        /// <summary>
        /// Number of processes Failed(M_PROC.FST= 'K')
        /// </summary>
        public int? NFSTK { get; set; }

        /// <summary>
        /// Number of processes Canceled(M_PROC.FST= 'A')
        /// </summary>
        public int? NFSTA { get; set; }

        /// <summary>
        /// Number of processes with macro-phase request Completed
        /// </summary>
        public int? NFSTP1O { get; set; }

        /// <summary>
        /// Number of processes with macro-phase request Failed
        /// </summary>
        public int? NFSTP1K { get; set; }

        /// <summary>
        /// Number of processes with macro-phase execution Completed
        /// </summary>
        public int? NFSTP2O { get; set; }

        /// <summary>
        /// Number of processes with macro-phase execution Pending(ongoing)
        /// </summary>
        public int? NFSTP2P { get; set; }

        /// <summary>
        /// Number of processes with macro-phase execution Failed
        /// </summary>
        public int? NFSTP2K { get; set; }

        /// <summary>
        /// Number of processes with macro-phase communication Completed
        /// </summary>
        public int? NFSTP3O { get; set; }

        /// <summary>
        /// Number of processes with macro-phase communication Failed
        /// </summary>
        public int? NFSTP3K { get; set; }

        /// <summary>
        /// X: Automatic Massive Work Order
        /// </summary>
        [StringBool]
        public bool? FAU { get; set; }

        /// <summary>
        /// Configuration in use at the time of the campaign generation (Json format)
        /// </summary>
        public string CCFG { get; set; }


        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(IDN), IDN)
                .Add(nameof(KCAM), KCAM)
                .Add(nameof(CAMID), CAMID)
                .Add(nameof(EXMD), EXMD)
                .Add(nameof(SRC), SRC)
                .Add(nameof(DTE), DTE)
                .Add(nameof(DAT), DAT);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_CAMEx : M_CAM
    {
        /// <summary>
        /// (SINFO) - Company description
        /// </summary>
        [Column(DbType.String)]
        public string SINFO_DNE1 { get; set; }

        /// <summary>
        /// (SINFO) - External Company Code
        /// </summary>
        public string SINFO_IDNEX { get; set; }

        /// <summary>
        /// Funct(M_CAM.NFSTO + M_CAM.NFSTK + M_CAM.NFSTA) number of finished processes
        /// </summary>
        public int NENDED { get; set; }

        /// <summary>
        /// Funct(((M_CAM.NFSTO + M_CAM.NFSTK + M_CAM.NFSTA) * 100) / NPDM) percentage of finished processes
        /// </summary>
        public double PCTENDED { get; set; }

        /// <summary>
        /// Funct((M_CAM.NFSTO * 100) / NPDM) percentage of completed processes
        /// </summary>
        public double PCTFSTO { get; set; }

        /// <summary>
        /// Funct((M_CAM.NFSTK * 100) / NPDM) percentage of failed processes
        /// </summary>
        public double PCTFSTK { get; set; }

        /// <summary>
        /// Funct((M_CAM.NFSTA * 100) / NPDM) percentage of canceled processes
        /// </summary>
        public double PCTFSTA { get; set; }

        /// <summary>
        /// Funct((M_CAM.NFSTP1O * 100) / NPDM) percentage of processes with macro-phase request Completed
        /// </summary>
        public double PCTFSTP1O { get; set; }

        /// <summary>
        /// Funct((M_CAM.NFSTP1K * 100) / NPDM) percentage of processes with macro-phase request Failed
        /// </summary>
        public double PCTFSTP1K { get; set; }

        /// <summary>
        /// Funct((M_CAM.NFSTP2O * 100) / NPDM) percentage of processes with macro-phase execution Completed
        /// </summary>
        public double PCTFSTP2O { get; set; }

        /// <summary>
        /// Funct((M_CAM.NFSTP2P * 100) / NPDM) percentage of processes with macro-phase execution Pending
        /// </summary>
        public double PCTFSTP2P { get; set; }

        /// <summary>
        /// Funct((M_CAM.NFSTP2K * 100) / NPDM) percentage of processes with macro-phase execution Failed
        /// </summary>
        public double PCTFSTP2K { get; set; }

        /// <summary>
        /// Funct((M_CAM.NFSTP3O * 100) / NPDM) percentage of processes with macro-phase communication Completed
        /// </summary>
        public double PCTFSTP3O { get; set; }

        /// <summary>
        /// Funct((M_CAM.NFSTP3K * 100) / NPDM) percentage of processes with macro-phase communication Failed
        /// </summary>
        public double PCTFSTP3K { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_CAM_StatisticForAutomatic 
    {
        public string CODMSE { get; set; }

        public string CODUTE { get; set; }

        public string DAT { get; set; }

        public int Failed { get; set; }

        public int Total { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_CAM_GraphStatistic
    {
        public OperationSign OperationSign { get; set; }

        public int Campaigns { get; set; }

        public int Processes { get; set; }

        public int Failed { get; set; }

        public int Working { get; set; }

        public int Completed { get; set; }
    }
}