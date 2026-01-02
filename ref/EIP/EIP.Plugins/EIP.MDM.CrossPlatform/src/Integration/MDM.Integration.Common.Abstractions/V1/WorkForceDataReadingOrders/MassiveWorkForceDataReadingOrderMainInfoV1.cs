using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    /// <summary>
    /// Main info of Massive Work Force data Reading Order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MassiveWorkForceDataReadingOrderMainInfoV1 : IMassiveWorkForceDataReadingOrderMainInfoV1
    {
        /// <summary>
        /// Identifier
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Reference to external massive work order code (description), chosen by caller
        /// </summary>
        [TrnMap(MdmProperty.ExternalCode)]
        public string ExternalCode { get; set; }

        /// <summary>
        /// Reference to external massive work order
        /// </summary>
        [TrnMap(MdmProperty.ExternalId)]
        public string ExternalId { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(ExternalCode), ExternalCode).Add(nameof(ExternalId), ExternalId);
        }
    }
}