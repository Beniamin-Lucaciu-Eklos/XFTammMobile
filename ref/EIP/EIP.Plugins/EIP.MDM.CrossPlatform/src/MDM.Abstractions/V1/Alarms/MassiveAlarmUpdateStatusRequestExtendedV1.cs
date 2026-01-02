using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MassiveAlarmUpdateStatusRequestExtendedV1 : ITrnDto
    {
        public MassiveAlarmUpdateStatusRequestV1 Request { get; private set; }
        public string OperatorId { get; set; }
        public string OperatorDescription { get; set; }

        public MassiveAlarmUpdateStatusRequestExtendedV1(MassiveAlarmUpdateStatusRequestV1 request)
        {
            Request = request;
        }
    }
}
