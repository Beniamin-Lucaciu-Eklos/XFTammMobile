using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class HesPluginMainInfoV1 : ITrnDto, ITrnAcquireService<HesPluginMainInfoV1>
    {
        /// <summary>
        /// Resource Id.
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Description Plugin.
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        public HesPluginMainInfoV1 Acquire(HesPluginMainInfoV1 other)
        {
            if (other is not null && other != this)
            {
                Id = other.Id;

                Description = other.Description;
            }

            return this;
        }
    }
}