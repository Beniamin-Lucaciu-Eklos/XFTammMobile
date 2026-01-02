using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    [ExcludeFromCodeCoverage]
    public class InternalReadingRawDataImportedV1 : ReadingRawDataV1
    {
        /// <summary>
        /// Import Outcome
        /// </summary>
        [TrnMap(MdmProperty.Outcome)]
        public MdmDataImportOutcome Outcome { get; set; }
    }
}
