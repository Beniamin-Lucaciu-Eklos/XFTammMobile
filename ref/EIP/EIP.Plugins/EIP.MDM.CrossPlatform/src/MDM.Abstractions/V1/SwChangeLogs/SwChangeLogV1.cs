using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs
{
    /// <summary>
    /// A Sw ChangeLog
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwChangeLogV1 : ITrnDto
    {
        /// <summary>
        /// Reference application for sw change
        /// </summary>
        [TrnMap(MdmProperty.Application)]
        public TrnEnum<TrnApplicationKind> Application { get; set; }

        /// <summary>
        /// Release date of sw change
        /// </summary>
        [TrnMap(MdmProperty.Date)]
        public DateTime Date { get; set; }

        /// <summary>
        /// Reference version
        /// </summary>
        [TrnMap(MdmProperty.Version)]
        public string Version { get; set; }

        /// <summary>
        /// Installation date (on customer)
        /// </summary>
        [TrnMap(MdmProperty.DeploymentDate)]
        public DateTime DeploymentDate { get; set; }

        /// <summary>
        /// Notes
        /// </summary>
        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }

        /// <summary>
        /// Required sw modules for sw change
        /// </summary>
        [TrnMap(MdmProperty.RequiredSwModule)]
        public SwModuleV1 RequiredSwModule { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .AddIf(() => nameof(Application), Application?.Value)
                .Add(nameof(Date), Date)
                .Add(nameof(Version), Version)
                .Add(nameof(Note), Note);
        }
    }
}