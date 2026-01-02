using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderExecutionParametersV1 : ITrnDto
    {
        public uint? ReductionFactor { get; set; }

        public string TariffCode { get; set; }

        public uint? PrimaryElementRatioTransformer { get; set; }

        public uint? SecondaryElementRatioTransformer { get; set; }
    }
}
