using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// A Work order (web interface)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebWorkForceOrderExtendedV1 : WebWorkForceOrderV1
    {
        /// <summary>
        /// Specific content of a handheld request
        /// </summary>
        [TrnMap(MdmProperty.WorkForceOrderContent)]
        public WorkOrderContentV1 WorkForceOrderContent { get; set; }

        /// <summary>
        /// Specific content of request
        /// </summary>
        [TrnMap(MdmProperty.Content)]
        public WorkOrderContentV1 Content { get; set; }

        /// <summary>
        /// WorkForce command info
        /// </summary>
        [TrnMap(MdmProperty.WorkForceCommandInfo)]
        public CommandInfoV1 WorkForceCommandInfo { get; set; }

        /// <summary>
        /// Hes command info
        /// </summary>
        [TrnMap(MdmProperty.HesCommandInfo)]
        public CommandInfoV1 HesCommandInfo { get; set; }

        /// <summary>
        /// Logs (Work force order activities)
        /// </summary>
        [TrnMap(MdmProperty.Logs)]
        public List<WorkForceOrderLogV1> Logs { get; set; }

        /// <summary>
        /// Readings
        /// </summary>
        [TrnMap(MdmProperty.Readings)]
        public List<ReadingBaseInfoV1> Readings { get; set; }       
        

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString());
        }
    }
}
