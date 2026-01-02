using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceCommunicationTestV1Filters : ITrnFilters
    {
        public TrnStringArrayFilter Id { get; set; }

        public TrnStringArrayFilter CompanyId { get; set; }

        public TrnStringArrayFilter RemoteReadingId { get; set; }

        public TrnEnumArrayFilter<MdmDeviceCommunicationTestStatus> Status { get; set; }

        public TrnEnumArrayFilter<MdmDeviceCommunicationFailReason> DeviceCommunicationInfoFailReason { get; set; }

        public TrnEnumArrayFilter<MdmDeviceCommunicationTestSource> Source { get; set; }

        public TrnDateTimeFilter Date { get; set; }
    }
}