using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Operators
{
    internal static class OperatorV1DefaultValuesHelper
    {
        public static void SetDefaultValues(OperatorV1 dto, ITrnContext context)
        {
            if (!dto.SwProfile?.Application.HasValue() ?? false)
                dto.SwProfile.Application = TrnApplicationKind.Web.Wrap(context);
        }
    }
}
