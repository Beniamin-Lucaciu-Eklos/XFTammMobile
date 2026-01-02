using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// Command: failure info
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CommandFailureInfoV1 : FailureInfoV1
    {
        public CommandFailureInfoV1() { }

        public CommandFailureInfoV1(FailureInfoV1 dto)
        {
            if (dto is not null)
            {
                Code = dto.Code;
                Message = dto.Message;
            }
        }
    }
}
