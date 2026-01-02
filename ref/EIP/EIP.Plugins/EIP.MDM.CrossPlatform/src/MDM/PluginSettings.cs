using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM
{
    [ExcludeFromCodeCoverage]
    public static class PluginSettings
    {
        public const string TAMMPluginCode = "MDM";

        public const string ModuleBase = "R-MDMBSE";

        public const string PermissionCommandSend = "PCS";

        public static readonly TrnDtoSettings Dto = TrnDtoSettings.Default;

        public const TrnMapperBehaviourKind MapperBehaviourKind = TrnMapperBehaviourKind.TerranovaAnsiDefaultMapperBehaviour;
    }
}