using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkForceOperatorV1 : ITrnDto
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
        /// Email
        /// </summary>
        [TrnMap(MdmProperty.Email)]
        public string Email { get; set; }

        /// <summary>
        /// Company to which the served municipality is associated
        /// </summary>
        [TrnMap(MdmProperty.OperationalUnits)]
        public List<WorkForceOperationalUnitV1> OperationalUnits { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(Id), Id)
                .Add(nameof(ExternalId), ExternalId)
                .Add(nameof(Description), Description);
        }
    }
}