using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Content regarding Work order outcome request
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderFinalizeActionContentV1
    {
        /// <summary>
        /// General work order outcome (True= positive outcome, False= negative outcome)
        /// </summary>
        public bool? Outcome { get; set; }

        /// <summary>
        /// Start date
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// End date
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// ERP Finalize date 
        /// </summary>
        public DateTime? FinalizeDate { get; set; }

        /// <summary>
        /// Device removal date (see Removal or Substitution work order)
        /// </summary>
        public DateTime? DeviceRemovalDate { get; set; }

        /// <summary>
        /// Removed device serial number (see Removal or Substitution work order)
        /// </summary>
        public string RemovedDeviceSerialNumber { get; set; }

        /// <summary>
        /// Device installation date (see Installation or Substitution work order)
        /// </summary>
        public DateTime? DeviceInstallationDate { get; set; }

        /// <summary>
        /// Installed device serial number (see Installation or Substitution work order)
        /// </summary>
        public string InstalledDeviceSerialNumber { get; set; }

        /// <summary>
        /// Note
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Content of readings, the infos depending from service
        /// </summary>
        public List<WorkOrderContentV1> Readings { get; set; }

        /// <summary>
        /// Outcome of a performed Work order in local (Wfm outcome)
        /// </summary>
        public byte[] WorkForceResult { get; set; }
    }
}
