using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    /// <summary>
    /// Codes of DataReading Work order 
    /// </summary>
    [ExcludeFromCodeCoverage]
    public abstract class MdmDataReadingCode
    {
        /// <summary>
        /// Load profiles reading
        /// </summary>
        public const string LoadProfiles = "LoadProfiles";

        /// <summary>
        /// Totalizers reading
        /// </summary>
        public const string Totalizers = "Totalizers";

        /// <summary>
        /// Complete measures reading
        /// </summary>
        public const string CompleteMeasures = "CompleteMeasures";
    }
}
