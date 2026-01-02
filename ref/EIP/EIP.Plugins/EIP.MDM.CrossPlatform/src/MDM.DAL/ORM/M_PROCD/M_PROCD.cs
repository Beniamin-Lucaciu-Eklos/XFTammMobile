using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD
{
    [ExcludeFromCodeCoverage]
    public class M_PROCDKEY : TrnModelKey
    {
        public const string Code = "M_PROCDKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Process Key
        /// </summary>
        public string KPROC { get; set; }

        /// <summary>
        /// Activity Key
        /// </summary>
        public string DKEY { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KPROC), KeyToString(DKEY)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KPROC = ToStringKey(keys[1]);
            DKEY = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KPROC) && IsKeyValid(DKEY);
        }
    }

    /// <summary>
    /// Processes: details of Macro-phase Execution
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_PROCD : M_PROCDKEY, ITrnModel, IProcCmdInfo
    {
        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Key MSE
        /// </summary>
        public string ADDKSE { get; set; }

        /// <summary>
        /// Overall Process Status
        /// </summary>
        public MdmCommandStatus FST { get; set; }

        /// <summary>
        /// Process Status Details (if Status = Ko)
        /// </summary>
        public string FSTD { get; set; }

        /// <summary>
        /// Ticket used to uniquely identify a command sent to HES
        /// </summary>
        [StringGuid]
        public Guid? HESTKT { get; set; }

        /// <summary>
        /// Ticket used to group commands in HES requests
        /// </summary>
        [StringGuid]
        public Guid? HESTKTGRP { get; set; }

        /// <summary>
        /// Request creation date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTRS { get; set; }

        /// <summary>
        /// Serialized Json request sent
        /// </summary>
        public string DATRS { get; set; }

        /// <summary>
        /// Response receiving date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTAR { get; set; }

        /// <summary>
        /// Serialized Json request received
        /// </summary>
        public string DATAR { get; set; }

        /// <summary>
        /// Outcome receiving date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTOR { get; set; }

        /// <summary>
        /// Execution date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTEX { get; set; }

        /// <summary>
        /// Serialized Json outcome received 
        /// </summary>
        public string DATOR { get; set; }

        /// <summary>
        /// Marker for scheduler processes
        /// </summary>
        public string PTAG { get; set; }

        /// <summary>
        /// Command content creation timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTR { get; set; }

        /// <summary>
        /// Command content data (serialized JSON)
        /// </summary>
        public string DAT { get; set; }

        /// <summary>
        /// Primary command flag
        /// </summary>
        [StringBool]
        public bool FPY { get; set; }

        /// <summary>
        /// Remote command flag
        /// </summary>
        [StringBool]
        public bool FRMT { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(FST), FST)
                .Add(nameof(FSTD), FSTD)
                .AddIf(() => nameof(DTRS), DTRS)
                .AddIf(() => nameof(DTAR), DTAR)
                .AddIf(() => nameof(DTOR), DTOR)
                .AddIf(() => nameof(DTEX), DTEX);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCDEx : M_PROCD
    {
        /// <summary>
        /// (M_PROC) - External Request Id
        /// </summary>
        public string REQID { get; set; }

        /// <summary>
        /// (M_PROC) - Activity Code (see <see cref="MdmWorkOrderCode"/>)
        /// </summary>
        public MdmInternalWorkOrderCode ACTC { get; set; }

        /// <summary>
        /// (M_PROC) - Supply point Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (MSE) - Device serial number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// (M_PROC) - Service
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// (M_PROC) - Overall Process Status
        /// </summary>
        public MdmWorkOrderStatus P_FST { get; set; }

        /// <summary>
        /// (M_PROC) - Start date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTS { get; set; }

        /// <summary>
        /// (M_PROC) - Due date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTE { get; set; }

        /// <summary>
        /// (MSE) - Remote Reading Id 
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// (XLUT) - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }

        /// <summary>
        /// Key M_PLG
        /// </summary>
        public string KPL { get; set; }

        /// <summary>
        /// (M_PROC) - Device serial number
        /// </summary>
        public string M_PROC_CODMSE { get; set; }

        /// <summary>
        /// (M_PROC) - Key MSE
        /// </summary>
        public string M_PROC_KSE { get; set; }


        /// <summary>
        /// (M_PROC) - Execuion mode: W = WorkForce, R = Remote
        /// </summary>
        public MdmWorkOrderExecutionMode M_PROC_EXMD { get; set; }

        /// <summary>
        /// (M_PROC) - Request content data (serialized JSON request)
        /// </summary>
        public string M_PROC_DAT { get; set; }

        /// <summary>
        /// Custom workflow: null for standard workflow (no custom workflow), H = External HES workflow (for example unplanned work force order generated by external hes or work force order executed by external hes), R = Reti workflow (for example work order generated by TAMM to notify to Reti)
        /// </summary>
        public string CFLOW { get; set; }

        /// <summary>
        /// (MSE) - CODMSE of additional meter (e.g. installed meter in case of Substitution command)
        /// </summary>
        public string MSE_ADDCODMSE { get; set; }

        /// <summary>
        /// (M_PROC) - Key M_CAM
        /// </summary>
        public string M_PROC_KCAM { get; set; }

        /// <summary>
        /// (M_PROC) - External reference (ex: ARGEG0001)
        /// </summary>
        public string M_PROC_EXTREF { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCD_SENT_INFO_WITHOUT_RESPONSE
    {
        public M_PROCDKEY Key { get; set; }
        public Guid? Hestkt { get; set; }
        public Guid? Hestktgrp { get; set; }
        public DateTime? Dtrs { get; set; }
        public string Datrs { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCD_REJECTED_INFO
    {
        public string Hestkt { get; set; }
        public string Fstd { get; set; }
        public DateTime? Dtar { get; set; }
        public string Datar { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCD_ACCEPTED_INFO
    {
        public string Hestkt { get; set; }
        public DateTime? Dtar { get; set; }
        public string Datar { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCD_PROCESSED_INFO
    {
        public M_PROCDKEY Key { get; set; }
        public MdmCommandStatus Fst { get; set; }
        public string Fstd { get; set; }
        public DateTime? Dtex { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCD_SENT_INFO
    {
        public M_PROCDKEY Key { get; set; }
        public MdmCommandStatus Fst { get; set; }
        public Guid? Hestkt { get; set; }
        public Guid? Hestktgrp { get; set; }
        public string Fstd { get; set; }
        public DateTime? Dtrs { get; set; }
        public string Datrs { get; set; }
        public DateTime? Dtar { get; set; }
        public string Datar { get; set; }
        public DateTime? Dtor { get; set; }
        public string Dator { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCD_UNDELIVERED_INFO
    {
        public M_PROCDKEY Key { get; set; }
        public string Fstd { get; set; }
        public DateTime? Dtrs { get; set; }
        public string Datrs { get; set; }
        public DateTime? Dtar { get; set; }
        public string Datar { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCD_UNDELIVERABLE_INFO
    {
        public M_PROCDKEY Key { get; set; }
        public string Fstd { get; set; }
        public DateTime Dtrs { get; set; }
        public string Datrs { get; set; }
    }
}