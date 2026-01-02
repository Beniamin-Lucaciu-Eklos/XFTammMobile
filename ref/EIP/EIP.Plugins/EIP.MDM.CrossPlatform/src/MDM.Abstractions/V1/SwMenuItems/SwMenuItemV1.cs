using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems
{
    /// <summary>
    /// A Sw Menu Items
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwMenuItemV1 : ITrnDto
    {
        /// <summary>
        /// Id of the Sw Menu Items
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Description of the Sw Menu Items
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Parent Id of the Sw Menu Items
        /// </summary>
        [TrnMap(MdmProperty.ParentId)]
        public string ParentId { get; set; }

        /// <summary>
        /// Url of the Sw Menu Items
        /// </summary>
        [TrnMap(MdmProperty.Url)]
        public string Url { get; set; }

        /// <summary>
        /// Index of the Sw Menu Items relating to ParentId
        /// </summary>
        [TrnMap(MdmProperty.Index)]
        public int Index { get; set; }

        /// <summary>
        /// List of the <see cref="MdmServiceKind"/> applicable for SmartMetering environment
        /// </summary>
        [TrnMap(MdmProperty.SmartMeteringApplicableServices)]
        public TrnEnumCollection<MdmServiceKind> SmartMeteringApplicableServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> applicable for SmartGrid environment 
        /// </summary>
        [TrnMap(MdmProperty.SmartGridApplicableServices)]
        public TrnEnumCollection<MdmServiceKind> SmartGridApplicableServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> applicable for SmartThings environment 
        /// </summary>
        [TrnMap(MdmProperty.SmartThingsApplicableServices)]
        public TrnEnumCollection<MdmServiceKind> SmartThingsApplicableServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> applicable for SmartLighting environment 
        /// </summary>
        [TrnMap(MdmProperty.SmartLightingApplicableServices)]
        public TrnEnumCollection<MdmServiceKind> SmartLightingApplicableServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> applicable for SmartNetwork environment 
        /// </summary>
        [TrnMap(MdmProperty.SmartNetworkApplicableServices)]
        public TrnEnumCollection<MdmServiceKind> SmartNetworkApplicableServices { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(ParentId), ParentId)
                .Add(nameof(Description), Description);
        }
    }
}