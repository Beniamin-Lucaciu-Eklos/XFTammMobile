using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public static class MdmWorkOrderPriorityLevel
    {
        public const int Lowest = 0;
        public const int Low = 1;
        public const int Medium = 2;
        public const int High = 3;
        public const int Highest = 4;
    }
}
