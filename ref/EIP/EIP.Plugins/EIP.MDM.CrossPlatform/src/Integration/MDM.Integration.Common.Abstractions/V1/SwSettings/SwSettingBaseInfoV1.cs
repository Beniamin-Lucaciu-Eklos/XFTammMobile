using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings
{
    /// <summary>
    /// A Sw Setting
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwSettingBaseInfoV1 : ITrnDto
    {
        /// <summary>
        /// Setting Key
        /// </summary>
        [TrnMap(MdmProperty.Key)]
        public string Key { get; set; }

        /// <summary>
        /// Setting Value
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public string Value { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Key), Key).Add(nameof(Value), Value);
        }
    }
}