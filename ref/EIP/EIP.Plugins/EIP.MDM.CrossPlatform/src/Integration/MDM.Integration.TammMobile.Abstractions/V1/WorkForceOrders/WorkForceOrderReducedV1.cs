using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// A reduced info of Work force order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkForceOrderReducedV1 : WorkOrderMainInfoV1
    {
        /// <summary>
        /// Work order kind, <see cref="MdmWorkOrderCode"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Device serial number
        /// </summary>
        [TrnMap(MdmProperty.DeviceSerialNumber)]
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Service, <see cref="MdmServiceKind"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public TrnEnum<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Work force oeprator
        /// </summary>
        [TrnMap(MdmProperty.WorkForceOperator)]
        public OperatorMainInfoV1 WorkForceOperator { get; set; }

        /// <summary>
        /// Creation Date
        /// </summary>
        [TrnMap(MdmProperty.CreationDate)]
        public DateTime CreationDate { get; set; }

        /// <summary>
        /// Description 
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Company 
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Status 
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmWorkForceOrderStatus> Status { get; set; }

        /// <summary>
        /// Linked work order Id: to be used when a work force work order is requested following a failed remote work order
        /// </summary>
        [TrnMap(MdmProperty.LinkedExternalId)]
        public string LinkedExternalId { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(Code), Code)
                .Add(nameof(SupplyPointCode), SupplyPointCode)
                .Add(nameof(DeviceSerialNumber), DeviceSerialNumber)
                .Add(nameof(Service), Service)
                .Add(nameof(CreationDate), CreationDate)
                .Add(nameof(Description), Description)
                .AddIf(() => nameof(WorkForceOperator), WorkForceOperator?.UserName)
                .AddIf(() => nameof(Company), Company?.Id)
                .Add(nameof(Status), Status)
                .Add(nameof(LinkedExternalId), LinkedExternalId);
        }
    }
}