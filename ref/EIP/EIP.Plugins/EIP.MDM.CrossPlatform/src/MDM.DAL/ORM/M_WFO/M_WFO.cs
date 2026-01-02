using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO
{
    [ExcludeFromCodeCoverage]
    public class M_WFOKEY : TrnModelKey
    {
        public const string Code = "M_WFOKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Work force order key
        /// </summary>
        public string KWFO { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KWFO)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KWFO = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KWFO);
        }
    }

    /// <summary>
    /// Work Force Order
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_WFO : M_WFOKEY, ITrnModel
    {
        /// <summary>
        /// External Id (ex: 0025000001-1)
        /// </summary>
        public string EXTID { get; set; }

        /// <summary>
        /// External Id of a Linked work force order
        /// </summary>
        public string EXTIDL { get; set; }

        /// <summary>
        /// Activity Code (see <see cref="MdmInternalWorkOrderCode"/>)
        /// </summary>
        public MdmInternalWorkOrderCode ACTC { get; set; }

        /// <summary>
        /// Local creation flag (true = create from local execution, null otherwise)
        /// </summary>
        [StringBool]
        public bool FWOC { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Device serial number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Request operator (Key table OPE)
        /// </summary>
        public string KOPR { get; set; }

        /// <summary>
        /// Work force execution operator (Key table OPE)
        /// </summary>
        public string KOPW { get; set; }

        /// <summary>
        /// Id of handheld downloading the work force order
        /// </summary>
        public string DEVICEID { get; set; }

        /// <summary>
        /// Overall status:D = Draft, A = Assigned, W = Downloaded on handheld, R = Outcome Received (to process), L = Waiting for Linked Order Outcome, H = Hes Command to be sent, S = Hes command sent, O = Completed, K = Failed, C = Canceled
        /// </summary>
        public MdmWorkForceOrderStatus FST { get; set; }

        /// <summary>
        /// Overall status details, if FST = K or FST = C
        /// </summary>
        public string FSTD { get; set; }

        /// <summary>
        /// Execution phase result: R = outcome received (to be processed), K = Ko, O = Ok
        /// </summary>
        public MdmWorkForceOrderPhaseResult? FSTW { get; set; }

        /// <summary>
        /// Execution phase result details (if FSTW = K)
        /// </summary>
        public string FSTWD { get; set; }

        /// <summary>
        /// Hes communication phase result: R = outcome received (to be processed), K = Ko, O = Ok
        /// </summary>
        public MdmWorkForceOrderPhaseResult? FSTH { get; set; }

        /// <summary>
        /// Creation date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTC { get; set; }

        /// <summary>
        /// Due date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTE { get; set; }

        /// <summary>
        /// Date of assignment (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTA { get; set; }

        /// <summary>
        /// Date of download (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTD { get; set; }

        /// <summary>
        /// Work force execution phase: Outcome received timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTORW { get; set; }

        /// <summary>
        /// Work force execution phase: execution timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTEXW { get; set; }

        /// <summary>
        /// Hes communication phase: request sent timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTRSH { get; set; }

        /// <summary>
        /// Hes communication phase: Outcome received timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTORH { get; set; }

        /// <summary>
        /// End date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTF { get; set; }

        /// <summary>
        /// Content data (serialized JSON): request and Tamm Mobile outcome
        /// </summary>
        public string DAT { get; set; }

        /// <summary>
        /// Request operator note
        /// </summary>
        public string NTER { get; set; }

        /// <summary>
        /// Work force operator note
        /// </summary>
        public string NTEW { get; set; }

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
    }

    [ExcludeFromCodeCoverage]
    public class M_WFOEx : M_WFO
    {
        /// <summary>
        /// (OPE.USN for KOPR) Request operator User name
        /// </summary>
        public string R_OPE_USN { get; set; }

        /// <summary>
        /// (OPE.DOP for KOPR) Request operator User name
        /// </summary>
        public string R_OPE_DOP { get; set; }

        /// <summary>
        /// (OPE.USN for KOPW) Work force operator User name
        /// </summary>
        public string W_OPE_USN { get; set; }

        /// <summary>
        /// (OPE.DOP for KOPW) Work force operator User name
        /// </summary>
        public string W_OPE_DOP { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_WFO_M_CMD_Ex : M_WFOEx
    {
        /// <summary>
        /// (M_CMD) Command Key, for Work Force Orders => KWFO
        /// </summary>
        public string H_CMD_KCMD { get; set; }

        /// <summary>
        /// (M_CMD) Activity Key
        /// </summary>
        public string H_CMD_DKEY { get; set; }

        /// <summary>
        /// (M_CMD) Status (see <see cref="MdmCommandStatus"/>)
        /// </summary>
        public MdmCommandStatus? H_CMD_FST { get; set; }

        /// <summary>
        /// (M_CMD) Status Details (if H_CMD_FST = K)
        /// </summary>
        public string H_CMD_FSTD { get; set; }

        /// <summary>
        /// Request creation date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? H_CMD_DTRS { get; set; }

        /// <summary>
        /// (M_CMD) Serialized Json request sent
        /// </summary>
        public string H_CMD_DATRS { get; set; }

        /// <summary>
        /// (M_CMD) Response receiving date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? H_CMD_DTAR { get; set; }

        /// <summary>
        /// Serialized Json request received
        /// </summary>
        public string H_CMD_DATAR { get; set; }

        /// <summary>
        /// (M_CMD) Outcome receiving date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? H_CMD_DTOR { get; set; }

        /// <summary>
        /// (M_CMD) Execution date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? H_CMD_DTEX { get; set; }

        /// <summary>
        /// (M_CMD) Serialized Json outcome received 
        /// </summary>
        public string H_CMD_DATOR { get; set; }

        /// <summary>
        /// Ticket used to uniquely identify a command sent to HES
        /// </summary>
        [StringGuid]
        public Guid? H_CMD_HESTKT { get; set; }

        /// <summary>
        /// Ticket used to group commands in HES requests
        /// </summary>
        [StringGuid]
        public Guid? H_CMD_HESTKTGRP { get; set; }

        /// <summary>
        /// Command content creation timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? H_CMD_DTR { get; set; }
    }
}
