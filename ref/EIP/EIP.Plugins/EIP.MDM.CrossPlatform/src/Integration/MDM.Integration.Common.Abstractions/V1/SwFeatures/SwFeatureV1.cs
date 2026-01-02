using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures
{
    /// <summary>
    /// A Sw Feature
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwFeatureV1 : SwFeatureBaseInfoV1
    {
        /// <summary>
        /// Id of Sw Feature
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Description of Sw Feature
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Kind of Sw Feature
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<TrnSwFeatureKind> Kind { get; set; }

        /// <summary>
        /// Application
        /// </summary>
        [TrnMap(MdmProperty.Application)]
        public TrnEnum<TrnApplicationKind> Application { get; set; }

        /// <summary>
        /// Encoding info of Sw Feature
        /// </summary>
        [TrnMap(MdmProperty.EncodingInfo)]
        public string EncodingInfo { get; set; }

        /// <summary>
        /// Sort value of Sw Feature
        /// </summary>
        [TrnMap(MdmProperty.SortValue)]
        public int? SortValue { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(Code), Code)
                .AddIf(() => nameof(Kind), Kind?.Value)
                .Add(nameof(Description), Description);
        }
    }
}