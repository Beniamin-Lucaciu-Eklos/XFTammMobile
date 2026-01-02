using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    /// <summary>
    /// Codes of EndDeviceConfiguration Work order 
    /// </summary>
    [ExcludeFromCodeCoverage]
    public abstract class MdmEndDeviceConfigurationCode
    {
        public const string ResourcePrefix = nameof(MdmEndDeviceConfigurationCode);

        public const string Pair = "Pair";

        public const string Unpair = "Unpair";

        public const string Reinitialize = "Reinitialize";

        public const string EditPairing = "EditPairing";

        public static readonly List<string> KnownEndDeviceConfigurationCodes = new List<string> {
            Pair,
            Unpair,
            Reinitialize,
            EditPairing,
        };
    }
}
