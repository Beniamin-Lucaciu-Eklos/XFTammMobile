using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD
{
    [ExcludeFromCodeCoverage]
    public class M_SCMDKEY : TrnModelKey
    {
        public const string Code = "M_SCMDKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Stand-alone command Key
        /// </summary>
        public string KSCMD { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KSCMD)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KSCMD = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KSCMD);
        }
    }

    /// <summary>
    /// Stand-alone command
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_SCMD : M_SCMDKEY, ITrnModel
    {
        /// <summary>
        /// Preparatory command (M_SCMD key)
        /// </summary>
        public string KPREP { get; set; }

        /// <summary>
        /// Command key (SUPACT = Supply activation, etc..)
        /// </summary>
        public string DKEY { get; set; }

        /// <summary>
        /// Request Id
        /// </summary>
        public string REQID { get; set; }

        /// <summary>
        /// External Reference (e.g. ARGEG0001)
        /// </summary>
        public string EXTREF { get; set; }

        /// <summary>
        /// Source: R = Reti, M = MDM, W = MDMW, D = MDMM (see <see cref="MdmErpCode>)"/> 
        /// </summary>
        public string SRC { get; set; }

        /// <summary>
        /// Target Id (depending on TTYP: if meter => CODMSE, etc)
        /// </summary>
        public string TID { get; set; }

        /// <summary>
        /// Target key table (depending on TTYP: if meter => MSE key, etc)
        /// </summary>
        public string TKEY { get; set; }

        /// <summary>
        /// Target Type: 'M' = meter, 'S' = Substation, 'T' = Transformer (see <see cref="MdmCommandTargetKind"/>)
        /// </summary>
        public MdmCommandTargetKind TTYP { get; set; }

        /// <summary>
        /// Supply point Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Key table UTE (related to CODUTE)
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Start date, requested or effective (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTS { get; set; }

        /// <summary>
        /// Due date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// End date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTF { get; set; }

        /// <summary>
        /// Stand-alone command status: N = New, S = Validation in progress, V = Validated, L = Waiting for Linked Command Outcome, C = Created (see M_CMD.FST='N'), P = Pending,  K = Failed, O = Completed, A = Canceled  (see <see cref="MdmStandAloneCommandStatus"/>)
        /// </summary>
        public MdmStandAloneCommandStatus FST { get; set; }

        /// <summary>
        /// Status details (if FST = K or FST = A)
        /// </summary>
        public string FSTD { get; set; }

        /// <summary>
        /// Request content data (serialized JSON request)
        /// </summary>
        public string DAT { get; set; }

        /// <summary>
        /// Erp communication status: N = New, P = Pending, K = Ko, O = Ok, D = Disabled  (see <see cref="MdmCommandErpCommunicationStatus"/>)
        /// </summary>
        public MdmCommandErpCommunicationStatus FSTC { get; set; }

        /// <summary>
        /// Erp communication details (if FSTC = K)
        /// </summary>
        public string FSTCD { get; set; }

        /// <summary>
        /// Erp communication: Outcome sent (serialized JSON)
        /// </summary>
        public string DATCS { get; set; }

        /// <summary>
        /// Erp communication Outcome sent timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTCS { get; set; }

        /// <summary>
        /// Erp communication: Outcome received (serialized JSON)
        /// </summary>
        public string DATCOR { get; set; }

        /// <summary>
        /// Processing tag (format yyyyMMddHHmmssfff)	
        /// </summary>
        public string PTAG { get; set; }

        /// <summary>
        /// Creation date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Creation operator 
        /// </summary>
        [StringTruncate(16)]
        public string UCS { get; set; }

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
    }

    [ExcludeFromCodeCoverage]
    public class M_SCMDEx : M_SCMD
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
        /// (M_CMD) - Status: N = New, P = Pending, K = Ko, O = Ok, C = Canceled, R = Received (to be processed)
        /// </summary>
        public MdmCommandStatus? M_CMD_FST { get; set; }

        /// <summary>
        /// (M_CMD) - Status Details (if FST = K)
        /// </summary>
        public string M_CMD_FSTD { get; set; }

        /// <summary>
        /// (M_CMD) - Ticket used to uniquely identify a command sent to HES
        /// </summary>
        [StringGuid]
        public Guid? M_CMD_HESTKT { get; set; }

        /// <summary>
        /// (M_CMD) - Ticket for a group of HES commands
        /// </summary>
        [StringGuid]
        public Guid? M_CMD_HESTKTGRP { get; set; }

        /// <summary>
        /// (M_CMD) - Request creation date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? M_CMD_DTRS { get; set; }

        /// <summary>
        /// (M_CMD) - Serialized Json request sent
        /// </summary>
        public string M_CMD_DATRS { get; set; }

        /// <summary>
        /// (M_CMD) - Response receiving date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? M_CMD_DTAR { get; set; }

        /// <summary>
        /// (M_CMD) - Serialized Json request received
        /// </summary>
        public string M_CMD_DATAR { get; set; }

        /// <summary>
        /// (M_CMD) - Outcome receiving date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? M_CMD_DTOR { get; set; }

        /// <summary>
        /// (M_CMD) - Execution date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? M_CMD_DTEX { get; set; }

        /// <summary>
        /// (M_CMD) - Serialized Json outcome received 
        /// </summary>
        public string M_CMD_DATOR { get; set; }

        /// <summary>
        /// (M_CMD) - Command content creation timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? M_CMD_DTR { get; set; }

        /// <summary>
        /// (M_CMD) - Command content data (serialized JSON)
        /// </summary>
        public string M_CMD_DAT { get; set; }

        /// <summary>
        /// (M_CMD) - Primary command flag
        /// </summary>
        [StringBool]
        public bool M_CMD_FPY { get; set; }


    }

    [ExcludeFromCodeCoverage]
    public class M_SCMD_SENT_NOTIFICATION_OUTCOME
    {
        public M_SCMDKEY Key { get; set; }
        public MdmCommandErpCommunicationStatus FSTC { get; set; }
        public string FSTCD { get; set; }
        public string DATCS { get; set; }
        public DateTime? DTCS { get; set; }
        public string DATCOR { get; set; }

        [StringTruncate(16)]
        public string UPS { get; set; }
        public DateTime? UPD { get; set; }
    }
}