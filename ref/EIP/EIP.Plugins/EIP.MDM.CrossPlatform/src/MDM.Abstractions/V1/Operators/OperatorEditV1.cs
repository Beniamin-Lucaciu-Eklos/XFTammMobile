using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators
{
    /// <summary>
    /// A operator to edit
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class OperatorEditV1 : ITrnDto
    {
        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Sw Profile Id
        /// </summary>
        [TrnMap(MdmProperty.SwProfileId)]
        public string SwProfileId { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> enabled for SmartMetering environment
        /// </summary>
        [TrnMap(MdmProperty.SmartMeteringEnabledServices)]
        public IEnumerable<MdmServiceKind> SmartMeteringEnabledServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> enabled for SmartGrid environment 
        /// </summary>
        [TrnMap(MdmProperty.SmartGridEnabledServices)]
        public IEnumerable<MdmServiceKind> SmartGridEnabledServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> enabled for SmartThings environment
        /// </summary>
        [TrnMap(MdmProperty.SmartThingsEnabledServices)]
        public IEnumerable<MdmServiceKind> SmartThingsEnabledServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> enabled for SmartLighting environment
        /// </summary>
        [TrnMap(MdmProperty.SmartLightingEnabledServices)]
        public IEnumerable<MdmServiceKind> SmartLightingEnabledServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> enabled for SmartNetwork environment
        /// </summary>
        [TrnMap(MdmProperty.SmartNetworkEnabledServices)]
        public IEnumerable<MdmServiceKind> SmartNetworkEnabledServices { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(Description), Description);
        }
    }
}