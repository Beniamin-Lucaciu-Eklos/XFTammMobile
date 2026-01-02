using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCOMTRACE
{
    [ExcludeFromCodeCoverage]
    public class M_MDMCOMTRACEKEY : TrnModelKey
    {
        public const string Code = "M_MDMCOMTRACEKEY";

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

    [ExcludeFromCodeCoverage]
    public class M_MDMCOMTRACE : M_MDMCOMTRACEKEY, ITrnModel
    {
        /// <summary>
        /// Company Id
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Communication date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTC { get; set; }

        /// <summary>
        /// External system: R = Reti, W = MDMW, D = MDMM, C= MCDM,  T = Terranova Hes,  A = Atlantica Hes, E = Enel Two Beat Hes, Z = Zecca Hes, I = IBM Hes 
        /// </summary>
        public MdmCommunicationsTraceExternalSystem EXTS { get; set; }

        /// <summary>
        /// Technology: Q = Queue, A = Web Api, S = Web service
        /// </summary>
        public MdmCommunicationsTraceTechnology TECH { get; set; }

        /// <summary>
        /// Raw value of communication (XML, json, etc.. Depends on Technology and External system)
        /// </summary>
        public string CVAL { get; set; }

        /// <summary>
        /// Direction: I = Incoming, O = Outcoming
        /// </summary>
        public MdmCommunicationsTraceDirection DIR { get; set; }

        /// <summary>
        /// Communication status: O = Communication occurred, K = Communication attempt Failed
        /// </summary>
        public MdmCommunicationsTraceCommunicationStatus FST { get; set; }

        /// <summary>
        /// Communication status details: http status code for web communication
        /// </summary>
        public string FSTD { get; set; }

        /// <summary>
        /// Content type, depends on Technology and External system: CMG = Commissioning, LVN = Low voltage network, CMO = Customer management order, MFD = Masterfiles - Device, MFS = Masterfiles - Supply point, MSD = Mastefiles - Supply point device,  MOU = Masterfiles - Operational unit, MOP = Masterfiles -Operator, REA = Reading, LP = Load profile, RRO = Reading order, UNP = Unplanned work order, VIR = Voltage interruption , VVR = Voltage variation, KEY = Device Key, WOU = Work order outcome, COU = Command outcome,  OTH = Other
        /// </summary>
        public MdmCommunicationsTraceContentType CTYP { get; set; }

        /// <summary>
        /// Communication type for Queue technology: R = Request, S = Response, P = Publish 
        /// </summary>
        public MdmCommunicationsTraceCommunicationTypeForQueueTechnology? QTYP { get; set; }

        /// <summary>
        /// URL (server address, port, e.g. '127.0.0.1:8080' , 't3://server.net:5000')
        /// </summary>
        public string URL { get; set; }

        /// <summary>
        /// Address: Route for Web Services and Web Api, Queue name for Queue (e.g.  For web api: 'api/mdm/v1/workorders/',  For queue: 'masterfiles/supplypoints/requests')
        /// </summary>
        public string ADDR { get; set; }

        /// <summary>
        /// Additional content (serialized content)
        /// </summary>
        public string DAT { get; set; }

        /// <summary>
        /// Creation date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_MDMCOMTRACEEx : M_MDMCOMTRACE
    {
        /// <summary>
        /// (SINFO) - Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }
    }
}