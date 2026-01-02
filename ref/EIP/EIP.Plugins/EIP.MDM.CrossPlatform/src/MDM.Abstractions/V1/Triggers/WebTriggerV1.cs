using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Triggers
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebTriggerV1 : ITrnDto 
    {
        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.TargetId)]
        public string TargetId { get; set; }

        /// <summary>
        /// Action, see <see cref="MdmEventTriggerAction"/>
        /// </summary>
        [TrnMap(MdmProperty.ActionCode)]
        public string ActionCode { get; set; }

        /// <summary>
        /// Action description (localized)
        /// </summary>
        [TrnMap(MdmProperty.ActionDescription)]
        public string ActionDescription { get; set; }

        /// <summary>
        /// Type, see <see cref="MdmEventTriggerType"/>
        /// </summary>
        [TrnMap(MdmProperty.TypeCode)]
        public string TypeCode { get; set; }

        /// <summary>
        /// Type description (localized)
        /// </summary>
        [TrnMap(MdmProperty.TypeDescription)]
        public string TypeDescription { get; set; }

        /// <summary>
        /// Creation Date
        /// </summary>
        [TrnMap(MdmProperty.CreationDate)]
        public DateTime CreationDate { get; set; }

        /// <summary>
        /// Processing Date
        /// </summary>
        [TrnMap(MdmProperty.ProcessingDate)]
        public DateTime? ProcessingDate { get; set; }

        /// <summary>
        /// Status: N = New, C = Completed, E = Error, X = Skipped
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmEventTriggerStatus> Status { get; set; }

        /// <summary>
        /// If Status = Error
        /// </summary>
        [TrnMap(MdmProperty.ErrorMessage)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Raw data for trigger, depending on Action and/or Type
        /// </summary>
        [TrnMap(MdmProperty.RawData)]
        public string RawData { get; set; }

        /// <summary>
        /// Company 
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }
    }
}
