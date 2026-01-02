using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkForceOperationalUnitV1 : ITrnDto
    {
        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// ExternalId
        /// </summary>
        [TrnMap(MdmProperty.ExternalId)]
        public string ExternalId { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public WorkForceOperationalUnitKind Kind { get; set; }


        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(Id), Id)
                .Add(nameof(ExternalId), ExternalId)
                .Add(nameof(Description), Description)
                .Add(nameof(Kind), Kind);
        }
    }
}