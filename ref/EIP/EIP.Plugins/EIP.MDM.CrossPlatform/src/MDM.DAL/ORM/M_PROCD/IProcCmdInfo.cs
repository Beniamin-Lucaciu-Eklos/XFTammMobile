using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD
{
    public interface IProcCmdInfo
    {        
        /// <summary>
        /// Key MSE
        /// </summary>
        string KSE { get; set; }

        /// <summary>
        /// Overall Process Status
        /// </summary>
        MdmCommandStatus FST { get; set; }

        /// <summary>
        /// Process Status Details (if Status = Ko)
        /// </summary>
        string FSTD { get; set; }

        /// <summary>
        /// Ticket used to uniquely identify a command sent to HES
        /// </summary>
        [StringGuid]
        Guid? HESTKT { get; set; }

        /// <summary>
        /// Ticket used to group commands in HES requests
        /// </summary>
        [StringGuid]
        Guid? HESTKTGRP { get; set; }

        /// <summary>
        /// Request creation date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        DateTime? DTRS { get; set; }

        /// <summary>
        /// Serialized Json request sent
        /// </summary>
        string DATRS { get; set; }

        /// <summary>
        /// Response receiving date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        DateTime? DTAR { get; set; }

        /// <summary>
        /// Serialized Json request received
        /// </summary>
        string DATAR { get; set; }

        /// <summary>
        /// Outcome receiving date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        DateTime? DTOR { get; set; }

        /// <summary>
        /// Execution date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        DateTime? DTEX { get; set; }

        /// <summary>
        /// Serialized Json outcome received 
        /// </summary>
        string DATOR { get; set; }

        /// <summary>
        /// Marker for scheduler processes
        /// </summary>
        string PTAG { get; set; }

        /// <summary>
        /// Command content data (serialized JSON)
        /// </summary>
        string DAT { get; set; }
    }
}
