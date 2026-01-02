using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Position
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class GPSPointV1 : ITrnDto
    {
        /// <summary>
        /// Resource Id.
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// X coordinate.
        /// Mandatory in POST and PUT.
        /// </summary>
        [TrnMap(MdmProperty.XCoordinate)]
        public double? XCoordinate { get; set; }

        /// <summary>
        /// Y coordinate.
        /// Mandatory in POST and PUT.
        /// </summary>
        [TrnMap(MdmProperty.YCoordinate)]
        public double? YCoordinate { get; set; }

        /// <summary>
        /// Z coordinate.
        /// Mandatory in POST and PUT.
        /// </summary>
        [TrnMap(MdmProperty.ZCoordinate)]
        public double? ZCoordinate { get; set; }

        /// <summary>
        /// Type of reference system.
        /// Mandatory in POST and PUT.
        /// </summary>
        [TrnMap(MdmProperty.MapDatum)]
        public TrnEnum<MdmMapDatumKind> MapDatum { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(XCoordinate), XCoordinate)
                .Add(nameof(YCoordinate), YCoordinate)
                .Add(nameof(ZCoordinate), ZCoordinate);
        }
    }
}