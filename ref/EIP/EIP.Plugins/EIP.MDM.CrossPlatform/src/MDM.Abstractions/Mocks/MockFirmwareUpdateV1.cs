using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Mocks.DeviceCommunicationRecords
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MockFirmwareUpdateV1 : ITrnDto
    {
        public DateTime ActivationDate { get; set; }
        public string Name { get; set; }
    }
}
