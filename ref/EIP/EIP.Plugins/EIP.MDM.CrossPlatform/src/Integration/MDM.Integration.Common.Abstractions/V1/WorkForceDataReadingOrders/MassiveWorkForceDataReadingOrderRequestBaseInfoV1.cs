using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public abstract class MassiveWorkForceDataReadingOrderRequestBaseInfoV1
    {
        public string Id { get; set; }

        public MdmServiceKind? Service { get; set; }

        public string RequestOperatorNote { get; set; }

        public DateTime? DueDate { get; set; }

        public string ExternalCode { get; set; }

        public MdmMassiveWorkForceDataReadingOrderExecutionMode? ExecutionMode { get; set; }

        public string ErpCode { get; set; }
    }
}