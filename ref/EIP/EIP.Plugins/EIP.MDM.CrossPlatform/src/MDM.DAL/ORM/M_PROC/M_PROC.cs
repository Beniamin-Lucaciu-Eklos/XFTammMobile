using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC
{
    [ExcludeFromCodeCoverage]
    public class M_PROCKEY : TrnModelKey
    {
        public const string Code = "M_PROCKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Process Key
        /// </summary>
        public string KPROC { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KPROC)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KPROC = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KPROC);
        }
    }

    /// <summary>
    /// Processes: header
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_PROC : M_PROCKEY, ITrnModel
    {
        /// <summary>
        /// External Request Id
        /// </summary>
        public string REQID { get; set; }

        /// <summary>
        /// Request Id of a Linked process
        /// </summary>
        public string REQIDL { get; set; }

        /// <summary>
        /// Campaign Key
        /// </summary>
        public string KCAM { get; set; }

        /// <summary>
        /// External Reference (e.g. ARGEG0001)
        /// </summary>
        [Column(DbType.String)]
        public string EXTREF { get; set; }

        /// <summary>
        /// External Activity Code (e.g. SOST, ATT)
        /// </summary>
        [Column(DbType.String)]
        public string EXTCODE { get; set; }

        /// <summary>
        /// Execuion mode: W = WorkForce, R = Remote
        /// </summary>
        public MdmWorkOrderExecutionMode EXMD { get; set; }

        /// <summary>
        /// Source: R = RETI, M = MDM, W = MDMW, D = MDMM,  H = HES (see <see cref="MdmWorkOrderSoftwareCode>)"/> 
        /// </summary>
        public string SRC { get; set; }

        /// <summary>
        /// Activity Code (see <see cref="MdmWorkOrderCode"/>)
        /// </summary>
        public MdmInternalWorkOrderCode ACTC { get; set; }

        /// <summary>
        /// Supply point Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Key table UTE (related to CODUTE): it may be null because requests are first stored and validate asynchronously via a scheduled method
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Device serial number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// Key table MSE (related to CODMSE): it may be null because requests are first stored and validate asynchronously via a scheduled method
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Start date, requested or effective, depending on process type (format yyyyMMddHHmmss)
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
        /// Priority (0 = Lowest, 1 = Low, 2 = Medium, 3 = High, 4 = Highest)
        /// </summary>
        public int PRTY { get; set; }

        /// <summary>
        /// Overall Process Status
        /// </summary>
        public MdmWorkOrderStatus FST { get; set; }

        /// <summary>
        /// Process Status Details (if Status = Ko) format as Code|Message.
        /// </summary>
        public string FSTD { get; set; }

        /// <summary>
        /// Difformities with Mobile or WFA applications
        /// </summary>
        public string ODDS { get; set; }

        /// <summary>
        /// Status Macro-phase 1
        /// </summary>
        public MdmWorkOrderMacroPhaseStatus? FSTP1 { get; set; }

        /// <summary>
        /// Status Macro-phase 2
        /// </summary>
        public MdmWorkOrderMacroPhaseStatus? FSTP2 { get; set; }

        /// <summary>
        /// Status Macro-phase 3
        /// </summary>
        public MdmWorkOrderMacroPhaseStatus? FSTP3 { get; set; }

        /// <summary>
        /// Request content data (serialized JSON request)
        /// </summary>
        public string DAT { get; set; }

        /// <summary>
        /// Creation date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Last editing operator 
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Last editing date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UPD { get; set; }

        /// <summary>
        /// Marker for scheduler processes
        /// </summary>
        public string PTAG { get; set; }

        /// <summary>
        /// Custom workflow: null for standard workflow (no custom workflow), H = External HES workflow (for example unplanned work force order generated by external hes or work force order executed by external hes), R = Reti workflow (for example work order generated by TAMM to notify to Reti)
        /// </summary>
        public string CFLOW { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
               .Add(nameof(CODUTE), CODUTE)
               .Add(nameof(CODMSE), CODMSE)
               .Add(nameof(REQID), REQID)
               .Add(nameof(EXMD), EXMD)
               .Add(nameof(SRC), SRC)
               .Add(nameof(DTE), DTE)
               .Add(nameof(DAT), DAT);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCEx : M_PROC
    {
        /// <summary>
        /// (SINFO) - Company description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// (SINFO) - External Company Code
        /// </summary>
        public string IDNEX { get; set; }

        /// <summary>
        /// (M_PROCLOG) - Micro Phase
        /// </summary>
        public MdmWorkOrderPhaseKind? LOG_PHS { get; set; }

        /// <summary>
        /// (M_PROCLOG) - Activity Key (refer to M_PROCD)
        /// </summary>
        public string LOG_DKEY { get; set; }

        /// <summary>
        /// (M_PROCLOG) - Activity Start (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? LOG_DTS { get; set; }

        /// <summary>
        /// (M_PROCLOG) - Activity End date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? LOG_DTR { get; set; }

        /// <summary>
        /// (M_PROCLOG) - Source: R = Reti, E = Generic Erp, M = MDM, W = MDMW, D = MDMM (see <see cref="MdmWorkOrderSoftwareCode>)"/> 
        /// </summary>
        public string LOG_SRC { get; set; }

        /// <summary>
        /// (M_PROCLOG) - Target: R = Reti, E = Generic Erp, M = MDM, H = Hes, W = MDMW, D = MDMM (see <see cref="MdmWorkOrderSoftwareCode>)"/> 
        /// </summary>
        public string LOG_TRG { get; set; }

        /// <summary>
        /// (M_PROCLOG) - Log Status
        /// </summary>
        public MdmWorkOrderActivityOutcome? LOG_FST { get; set; }

        /// <summary>
        /// (M_PROCLOG) - Log Status Details (if FST = Ko)
        /// </summary>
        public string LOG_FSTD { get; set; }

        /// <summary>
        /// (M_PROCLOG) - Operator
        /// </summary>
        public string LOG_UCS { get; set; }

        /// <summary>
        /// (M_PROCD) - Primary command execution date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? M_PROCD_DTEX { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCforMassive : M_PROCEx
    {
        /// <summary>
        /// Funct(M_PROC) - Number of supply points involved
        /// </summary>
        public int? NUM_UTE { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes completed 
        /// </summary>
        public int? NUM_CM { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes to be precessed
        /// </summary>
        public int? NUM_FST_NEW { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in progress
        /// </summary>
        public int? NUM_FST_PROG { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes completed successfully
        /// </summary>
        public int? NUM_FST_OK { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes failed
        /// </summary>
        public int? NUM_FST_FAIL { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes cancelled
        /// </summary>
        public int? NUM_FST_CANC { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 1 new
        /// </summary>
        public int? NUM_FSTP1_NEW { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 1 in progress
        /// </summary>
        public int? NUM_FSTP1_PROG { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 1 completed
        /// </summary>
        public int? NUM_FSTP1_OK { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 1 failed
        /// </summary>
        public int? NUM_FSTP1_FAIL { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 2 new
        /// </summary>
        public int? NUM_FSTP2_NEW { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 2 in progress
        /// </summary>
        public int? NUM_FSTP2_PROG { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 2 completed
        /// </summary>
        public int? NUM_FSTP2_OK { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 2 failed
        /// </summary>
        public int? NUM_FSTP2_FAIL { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 3 new
        /// </summary>
        public int? NUM_FSTP3_NEW { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 3 in progress
        /// </summary>
        public int? NUM_FSTP3_PROG { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 3 completed
        /// </summary>
        public int? NUM_FSTP3_OK { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Number of processes in Macro-phase 3 failed
        /// </summary>
        public int? NUM_FSTP3_FAIL { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes completed 
        /// </summary>
        public double? PCT_CM { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of new processes 
        /// </summary>
        public double? PCT_FST_NEW { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of in progress processes 
        /// </summary>
        public double? PCT_FST_PROG { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes completed successfully
        /// </summary>
        public double? PCT_FST_OK { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes completed failed
        /// </summary>
        public double? PCT_FST_FAIL { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes cancelled
        /// </summary>
        public double? PCT_FST_CANC { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 1 new
        /// </summary>
        public double? PCT_FSTP1_NEW { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 1 progress
        /// </summary>
        public double? PCT_FSTP1_PROG { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 1 completed
        /// </summary>
        public double? PCT_FSTP1_OK { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 1 failed
        /// </summary>
        public double? PCT_FSTP1_FAIL { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 2 new
        /// </summary>
        public double? PCT_FSTP2_NEW { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 2 progress
        /// </summary>
        public double? PCT_FSTP2_PROG { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 2 completed
        /// </summary>
        public double? PCT_FSTP2_OK { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 2 failed
        /// </summary>
        public double? PCT_FSTP2_FAIL { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 3 new
        /// </summary>
        public double? PCT_FSTP3_NEW { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 3 progress
        /// </summary>
        public double? PCT_FSTP3_PROG { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 3 completed
        /// </summary>
        public double? PCT_FSTP3_OK { get; set; }

        /// <summary>
        /// Funct(M_PROC) - Percentage of processes in Macro-phase 3 failed
        /// </summary>
        public double? PCT_FSTP3_FAIL { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROC_SENT_NOTIFICATION_OUTCOME
    {
        public M_PROCKEY Key { get; set; }
        public MdmWorkOrderStatus Fst { get; set; }
        public MdmWorkOrderMacroPhaseStatus? Fstp3 { get; set; }
        public DateTime? Upd { get; set; }
        public DateTime? Dtf { get; set; }
        public string Datcrr { get; set; }
        public DateTime? Dtcrrr { get; set; }
        public string Datcrs { get; set; }
        public DateTime? Dtcrs { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROC_STATUS_INFO
    {
        public M_PROCKEY Key { get; set; }
        public MdmWorkOrderStatus FST { get; set; }
        public MdmWorkOrderMacroPhaseStatus FSTP1 { get; set; }
        public MdmWorkOrderMacroPhaseStatus FSTP2 { get; set; }
        public MdmWorkOrderMacroPhaseStatus FSTP3 { get; set; }
        public string FSTD { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTF { get; set; }
        public DateTime? UPD { get; set; }

        [StringTruncate(16)]
        public string UPS { get; set; }
    }
}