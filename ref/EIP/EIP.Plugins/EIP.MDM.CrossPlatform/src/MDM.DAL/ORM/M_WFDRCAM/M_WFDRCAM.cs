using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRCAM
{
    [ExcludeFromCodeCoverage]
    public class M_WFDRCAMKEY : TrnModelKey
    {
        public const string Code = "M_WFDRCAMKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Data Reading Campaign Key
        /// </summary>
        public string KWFDR { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KWFDR)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KWFDR = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KWFDR);
        }
    }

    /// <summary>
    /// Work Force Data Reading Campaign 
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_WFDRCAM : M_WFDRCAMKEY, ITrnModel
    {
        /// <summary>
        /// 	--Overall status: N = New, A = Assigned, D = Downloading On Handheld , W = Downloaded on handheld, I = Outcome receiving, R = Outcome Received (to process), P = Partial (final status), O = Completed (final status), K = Failed (final status), C = Canceled (final status)
        /// </summary>
        public MdmMassiveWorkForceDataReadingOrderStatus FST { get; set; }
        /// <summary>
        /// Service Key
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// External Id (ex: 0025000001-1)
        /// </summary>
        public string EXTID { get; set; }

        /// <summary>
        /// External Code
        /// </summary>
        public string EXTCODE { get; set; }

        /// <summary>
        /// Execution mode: D = WalkBy-DriveBy
        /// </summary>
        public MdmMassiveWorkForceDataReadingOrderExecutionMode EXMD { get; set; }

        /// <summary>
        /// Source: R = RETI, M = MDM, W = MDMW, D = MDMM,  H = HES (see <see cref="MdmWorkOrderSoftwareCode>)"/> 
        /// </summary>
        public string SRC { get; set; }

        /// <summary>
        /// Request operator (Key table OPE)
        /// </summary>
        public string KOPR { get; set; }

        /// <summary>
        /// Work force execution operator (Key table OPE)
        /// </summary>
        public string KOPW { get; set; }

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
        /// Download start date on handheld (yyyyMMddHHmmss)  
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTDS { get; set; }

        /// <summary>
        ///Download end date on handheld (yyyyMMddHHmmss) 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTDE { get; set; }

        /// <summary>
        /// Date of the first block of outcomes (yyyyMMddHHmmss) 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTORS { get; set; }

        /// <summary>
        /// Date of the last block of outcomes (yyyyMMddHHmmss) 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTORE { get; set; }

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
        /// Number of Measurement Points acquired with Success (M_WFDRO.FST='O')
        /// </summary>
        public int NFSTO { get; set; }

        /// <summary>
        /// Number of Measurement Points acquired with Error (M_WFDRO.FST='K')
        /// </summary>
        public int NFSTK { get; set; }

        /// <summary>
        /// Threshold taken from  M_SCFG.PARAM = 'HWDRPERC'
        /// </summary>
        public int TSHD { get; set; }
        
        /// <summary>
        /// Number of Measurement Points involved 
        /// </summary>
        public int NPI { get; set; }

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
        /// Creation date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }


        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(FST), FST)
                .Add(nameof(KS), KS)
                .Add(nameof(EXTID), EXTID)
                .Add(nameof(EXTCODE), EXTCODE)
                .Add(nameof(EXMD), EXMD)
                .Add(nameof(SRC), SRC)
                .Add(nameof(KOPR), KOPR)
                .Add(nameof(KOPW), KOPW)
                .Add(nameof(DTE), DTE)
                .Add(nameof(DTA), DTA)
                .Add(nameof(DTDS), DTDS)
                .Add(nameof(DTDE), DTDE)
                .Add(nameof(DTORS), DTORS)
                .Add(nameof(DTORE), DTORE)
                .Add(nameof(DTF), DTF)
                .Add(nameof(NTER), NTER)
                .Add(nameof(NTEW), NTEW)
                .Add(nameof(NPI), NPI)
                .Add(nameof(NFSTO), NFSTO)
                .Add(nameof(NFSTK), NFSTK)
                .Add(nameof(DAT), DAT)
                .Add(nameof(UPS), UPS)
                .Add(nameof(UPD), UPD);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_WFDRCAMEx : M_WFDRCAM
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

        /// <summary>
        /// company name
        /// </summary>
        public string SINFO_DNE1 { get; set; }

    }
    public class M_WFDRCAM_StatusChange : M_WFDRCAMKEY
    {
        /// <summary>
        /// 	--Overall status: N = New, A = Assigned, D = Downloading On Handheld , W = Downloaded on handheld, I = Outcome receiving, R = Outcome Received (to process), P = Partial (final status), O = Completed (final status), K = Failed (final status), C = Canceled (final status)
        /// </summary>
        public MdmMassiveWorkForceDataReadingOrderStatus FST_Current { get; set; }
        /// <summary>
        /// 	--Overall status: N = New, A = Assigned, D = Downloading On Handheld , W = Downloaded on handheld, I = Outcome receiving, R = Outcome Received (to process), P = Partial (final status), O = Completed (final status), K = Failed (final status), C = Canceled (final status)
        /// </summary>
        public MdmMassiveWorkForceDataReadingOrderStatus FST_New { get; set; }

        /// <summary>
        /// Download start date on handheld (yyyyMMddHHmmss)  
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTDS { get; set; }

        /// <summary>
        ///Download end date on handheld (yyyyMMddHHmmss) 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTDE { get; set; }

        /// <summary>
        /// Date of the first block of outcomes (yyyyMMddHHmmss) 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTORS { get; set; }

        /// <summary>
        /// Date of the last block of outcomes (yyyyMMddHHmmss) 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTORE { get; set; }

        /// <summary>
        /// Number of Measurement Points involved 
        /// </summary>
        public int? NPI { get; set; }

        /// <summary>
        /// End date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTF { get; set; }

        /// <summary>
        /// Date of assignment to the operator (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTA { get; set; }

        /// <summary>
        /// Work force operator note
        /// </summary>
        public string NTEW { get; set; }

        /// <summary>
        /// Last editing operator 
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }
    }
        
}