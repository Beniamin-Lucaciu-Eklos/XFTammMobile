using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD
{
    [ExcludeFromCodeCoverage]
    public class M_CMDKEY : TrnModelKey
    {
        public const string Code = "M_CMDKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Command Key, depending on TSRC: if P (Process) => KPROC, W (WorkForceOrder) => KWFO
        /// </summary>
        public string KCMD { get; set; }

        /// <summary>
        /// Activity Key
        /// </summary>
        public string DKEY { get; set; }

        /// <summary>
        /// Source type: P = Process, W = Work force order, S = Stand alone command
        /// </summary>
        public MdmCommandSource TSRC { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KCMD), KeyToString(DKEY), KeyEnumToString(TSRC)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KCMD = ToStringKey(keys[1]);
            DKEY = ToStringKey(keys[2]);
            TSRC = ToEnumKey<MdmCommandSource>(keys[3]).Value;
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KCMD) && IsKeyValid(DKEY) && IsKeyValid(TSRC);
        }
    }

    /// <summary>
    /// Commands (linked to remote and work force activities)
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_CMD : M_CMDKEY, ITrnModel
    {
        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Status (see <see cref="MdmCommandStatus"/>)
        /// </summary>
        public MdmCommandStatus FST { get; set; }

        /// <summary>
        /// Status Details (if FST = K)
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
    public class M_CMDEx : M_CMD
    {
        /// <summary>
        /// (M_PROC) - Request Id
        /// </summary>
        public string REQID { get; set; }

        /// <summary>
        /// (M_PROC) - External Id
        /// </summary>
        public string EXTID { get; set; }

        /// <summary>
        /// (M_PROC) - Activity Code (see <see cref="MdmWorkOrderCode"/>)
        /// </summary>
        public MdmInternalWorkOrderCode? ACTC { get; set; }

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
        /// Target Id (depending on TTYP: if meter => CODMSE, etc)
        /// </summary>
        public string TID { get; set; }

        /// <summary>
        /// Target key table (depending on TTYP: if meter => MSE key, etc)
        /// </summary>
        public string TKEY { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_CMD_SENT_INFO_WITHOUT_RESPONSE
    {
        public M_CMDKEY Key { get; set; }
        public Guid? Hestkt { get; set; }
        public Guid? Hestktgrp { get; set; }
        public DateTime? Dtrs { get; set; }
        public string Datrs { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_CMD_REJECTED_INFO
    {
        public string Hestkt { get; set; }
        public string Fstd { get; set; }
        public DateTime? Dtar { get; set; }
        public string Datar { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_CMD_ACCEPTED_INFO
    {
        public string Hestkt { get; set; }
        public DateTime? Dtar { get; set; }
        public string Datar { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_CMD_PROCESSED_INFO
    {
        public M_CMDKEY Key { get; set; }
        public MdmCommandStatus Fst { get; set; }
        public string Fstd { get; set; }
        public DateTime? Dtex { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_CMD_SENT_INFO
    {
        public M_CMDKEY Key { get; set; }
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
    public class M_CMD_UNDELIVERED_INFO
    {
        public M_CMDKEY Key { get; set; }
        public string Fstd { get; set; }
        public DateTime? Dtrs { get; set; }
        public string Datrs { get; set; }
        public DateTime? Dtar { get; set; }
        public string Datar { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_CMD_UNDELIVERABLE_INFO
    {
        public M_CMDKEY Key { get; set; }
        public string Fstd { get; set; }
        public DateTime Dtrs { get; set; }
        public string Datrs { get; set; }
    }
}