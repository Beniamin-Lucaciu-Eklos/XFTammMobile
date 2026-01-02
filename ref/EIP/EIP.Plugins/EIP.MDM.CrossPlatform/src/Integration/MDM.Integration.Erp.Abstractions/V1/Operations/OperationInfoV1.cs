using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Operations
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class OperationInfoV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<TrnOperationKind> Kind { get; set; }

        [TrnMap(MdmProperty.Status)]
        public TrnEnum<TrnOperationStatus> Status { get; set; }

        [TrnMap(MdmProperty.AffectedItems)]
        public int AffectedItems { get; set; }

        [TrnMap(MdmProperty.DataType)]
        public string DataType { get; set; }
    }
}