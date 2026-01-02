using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AutomaticMassiveWorkOrderStatisticsV1 : ITrnDto
    {
        /// <summary>
        /// OperationSign
        /// </summary>
        [TrnMap(MdmProperty.OperationSign)]
        public TrnEnum<OperationSign> OperationSign { get; set; }

        /// <summary>
        /// NumberOfProcesses
        /// </summary>
        [TrnMap(MdmProperty.NumberOfProcesses)]
        public int? NumberOfProcesses { get; set; }


        /// <summary>
        /// NumberOfCampaigns 
        /// </summary>
        [TrnMap(MdmProperty.NumberOfCampaigns)]
        public int? NumberOfCampaigns { get; set; }

        /// <summary>
        /// NumberOfProcessInWorking 
        /// </summary>
        [TrnMap(MdmProperty.NumberOfProcessInWorking)]

        public int? NumberOfProcessInWorking { get; set; }

        /// <summary>
        /// NumberOfProcessFailed
        /// </summary>
        [TrnMap(MdmProperty.NumberOfProcessFailed)]
        public int? NumberOfProcessFailed { get; set; }


        /// <summary>
        /// NumberOfProcessCompleted
        /// </summary>
        [TrnMap(MdmProperty.NumberOfProcessCompleted)]
        public int? NumberOfProcessCompleted { get; set; }
    }
}
